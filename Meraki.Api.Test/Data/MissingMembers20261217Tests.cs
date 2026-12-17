using Meraki.Api.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Reflection;

namespace Meraki.Api.Test.Data;

/// <summary>
/// Members the live API returns that the models lacked. Deserializing with
/// MissingMemberHandling.Error, as JsonMissingMemberHandling.ThrowOnError does, fails on any
/// member the model lacks. All sample values are invented.
/// </summary>
public class MissingMembers20261217Tests
{
	private static readonly JsonSerializerSettings _strictSettings = new()
	{
		MissingMemberHandling = MissingMemberHandling.Error,
		Converters = [new StringEnumConverter()]
	};

	// The same null handling and enum conversion as the client's request serializer
	private static readonly JsonSerializerSettings _requestSettings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		Converters = [new StringEnumConverter()]
	};

	// GET /networks/{networkId}/appliance/vpn/siteToSiteVpn
	private const string SiteToSiteVpnJson = """
		{
			"mode": "spoke",
			"peerSgtCapable": false,
			"hubs": [
				{
					"hubId": "N_1",
					"name": "Example hub",
					"useDefaultRoute": true,
					"vrfs": [{ "id": "0", "name": "Default" }]
				},
				{
					"hubId": "N_2",
					"name": null,
					"useDefaultRoute": false,
					"vrfs": []
				}
			],
			"subnets": [
				{
					"localSubnet": "192.0.2.0/25",
					"useVpn": true,
					"name": "Example VLAN",
					"type": "vlan",
					"vrf": null,
					"addresses": [
						{
							"ipVersion": "ipv4",
							"subnet": "192.0.2.0/25",
							"origin": "any",
							"pool": null,
							"mask": null
						},
						{
							"ipVersion": "ipv4",
							"subnet": "192.0.2.128/25",
							"origin": null,
							"pool": "Example pool",
							"mask": "25"
						}
					],
					"nat": {
						"enabled": true,
						"remoteSubnet": "198.51.100.0/25",
						"legacy": { "oneToManyNat": { "enabled": false } }
					}
				},
				{
					"localSubnet": "203.0.113.0/24",
					"useVpn": false,
					"name": "Example route",
					"type": "route",
					"vrf": { "name": "Example VRF" },
					"addresses": [],
					"nat": { "enabled": false, "legacy": { "oneToManyNat": null } }
				},
				{
					"localSubnet": "198.51.100.128/25",
					"useVpn": false,
					"name": null,
					"type": "anyconnectVpn",
					"vrf": null,
					"addresses": null,
					"nat": { "enabled": false, "legacy": null }
				}
			],
			"subnet": { "nat": { "isAllowed": true } }
		}
		""";

	// GET /organizations/{organizationId}/appliance/trafficShaping/vpnExclusions/byNetwork
	private const string VpnExclusionsJson = """
		{
			"items": [
				{
					"networkId": "L_1",
					"networkName": "Example network",
					"custom": [
						{
							"protocol": "tcp",
							"destination": "203.0.113.0/24",
							"port": "443",
							"source": { "cidr": "192.0.2.0/24", "port": "any", "vlanId": null }
						},
						{
							"protocol": "any",
							"destination": "198.51.100.0/24",
							"port": "any",
							"source": { "cidr": null, "port": "any", "vlanId": "10" }
						}
					],
					"majorApplications": [
						{
							"id": "meraki:vpnExclusion/application/1",
							"name": "Example major application",
							"protocol": "udp",
							"source": { "cidr": "192.0.2.64/26", "port": "any", "vlanId": null }
						},
						{
							"id": "meraki:vpnExclusion/application/2",
							"name": "Another major application",
							"protocol": "any",
							"source": null
						}
					],
					"applications": [
						{
							"id": "meraki:layer7/application/1",
							"name": "Example application",
							"protocol": "dns",
							"source": { "cidr": "192.0.2.128/26", "port": "53", "vlanId": null }
						}
					]
				}
			]
		}
		""";

	// GET /organizations/{organizationId}/wireless/airMarshal/settings/byNetwork
	private const string AirMarshalSettingsJson = """
		{
			"items": [
				{
					"networkId": "L_1",
					"defaultPolicy": "allow",
					"scan": { "enabled": false, "days": [], "time": 0 }
				},
				{
					"networkId": "L_2",
					"defaultPolicy": "block",
					"scan": { "enabled": true, "days": ["example"], "time": 5 }
				},
				{
					"networkId": "L_3",
					"defaultPolicy": "block",
					"scan": null
				}
			],
			"meta": { "counts": { "items": { "total": 3, "remaining": 0 } } }
		}
		""";

	private const string CidrSourceJson = "\"source\":{\"cidr\":\"192.0.2.0/24\",\"port\":\"any\"}";

	private static T Deserialize<T>(string json)
		=> JsonConvert.DeserializeObject<T>(json, _strictSettings)!;

	private static TrafficShapingVpnExclusionsCustomSource CreateCidrSource()
		=> new() { Cidr = "192.0.2.0/24", Port = "any" };

	private static PropertyInfo GetProperty(Type type, string propertyName)
	{
		var property = type.GetProperty(propertyName);
		_ = property.Should().NotBeNull();
		return property!;
	}

	[Fact]
	public void DeserializeSiteToSiteVpn_HubName_Succeeds()
	{
		var vpn = Deserialize<SiteToSiteVpn>(SiteToSiteVpnJson);

		_ = vpn.Hubs.Should().HaveCount(2);
		_ = vpn.Hubs[0].Name.Should().Be("Example hub");
		_ = vpn.Hubs[1].Name.Should().BeNull();
	}

	[Fact]
	public void DeserializeSiteToSiteVpn_SubnetNameTypeAndVrf_Succeeds()
	{
		var subnets = Deserialize<SiteToSiteVpn>(SiteToSiteVpnJson).Subnets;

		_ = subnets.Select(s => s.Name).Should().Equal("Example VLAN", "Example route", null);
		_ = subnets.Select(s => s.Type).Should().Equal("vlan", "route", "anyconnectVpn");
		_ = subnets[0].Vrf.Should().BeNull();
		_ = subnets[1].Vrf.Should().NotBeNull();
		_ = subnets[1].Vrf!.Name.Should().Be("Example VRF");
	}

	[Fact]
	public void DeserializeSiteToSiteVpn_SubnetAddresses_Succeeds()
	{
		var subnets = Deserialize<SiteToSiteVpn>(SiteToSiteVpnJson).Subnets;

		var addresses = subnets[0].Addresses;
		_ = addresses.Should().HaveCount(2);
		_ = addresses![0].IpVersion.Should().Be("ipv4");
		_ = addresses[0].Subnet.Should().Be("192.0.2.0/25");
		_ = addresses[0].Origin.Should().Be("any");
		_ = addresses[0].Pool.Should().BeNull();
		_ = addresses[0].Mask.Should().BeNull();
		_ = addresses[1].Origin.Should().BeNull();
		_ = addresses[1].Pool.Should().Be("Example pool");
		_ = addresses[1].Mask.Should().Be("25");
		_ = subnets[1].Addresses.Should().BeEmpty();
		_ = subnets[2].Addresses.Should().BeNull();
	}

	[Fact]
	public void DeserializeSiteToSiteVpn_SubnetNatLegacy_Succeeds()
	{
		var subnets = Deserialize<SiteToSiteVpn>(SiteToSiteVpnJson).Subnets;

		_ = subnets[0].Nat!.Legacy!.OneToManyNat.Should().NotBeNull();
		_ = subnets[0].Nat!.Legacy!.OneToManyNat!.Enabled.Should().BeFalse();
		_ = subnets[1].Nat!.Legacy.Should().NotBeNull();
		_ = subnets[1].Nat!.Legacy!.OneToManyNat.Should().BeNull();
		_ = subnets[2].Nat!.Legacy.Should().BeNull();
	}

	[Fact]
	public void DeserializeVpnExclusionsByNetwork_Sources_Succeeds()
	{
		var response = Deserialize<TrafficShapingVpnExclusionsByNetworkResponse>(VpnExclusionsJson);

		var network = response.Items.Should().ContainSingle().Subject;
		_ = network.Custom![0].Source!.Cidr.Should().Be("192.0.2.0/24");
		_ = network.Custom[0].Source!.VlanId.Should().BeNull();
		_ = network.Custom[1].Source!.Cidr.Should().BeNull();
		_ = network.Custom[1].Source!.VlanId.Should().Be("10");
		_ = network.MajorApplications![0].Protocol.Should().Be(TrafficShapingVpnExclusionsCustomProtocol.Udp);
		_ = network.MajorApplications[0].Source!.Cidr.Should().Be("192.0.2.64/26");
		_ = network.MajorApplications[0].Source!.Port.Should().Be("any");
		_ = network.MajorApplications[1].Source.Should().BeNull();
		var application = network.Applications.Should().ContainSingle().Subject;
		_ = application.Protocol.Should().Be(TrafficShapingVpnExclusionsCustomProtocol.Dns);
		_ = application.Source!.Cidr.Should().Be("192.0.2.128/26");
		_ = application.Source.Port.Should().Be("53");
	}

	[Fact]
	public void DeserializeAirMarshalSettingsByNetwork_Scan_Succeeds()
	{
		var items = Deserialize<AirMarshalSettingsByNetwork>(AirMarshalSettingsJson).Items;

		_ = items.Should().HaveCount(3);
		_ = items[0].Scan.Should().NotBeNull();
		_ = items[0].Scan!.Enabled.Should().BeFalse();
		_ = items[0].Scan!.Days.Should().BeEmpty();
		_ = items[0].Scan!.Time.Should().Be(0);
		_ = items[1].Scan!.Enabled.Should().BeTrue();
		_ = items[1].Scan!.Days.Should().Equal("example");
		_ = items[1].Scan!.Time.Should().Be(5);
		_ = items[2].Scan.Should().BeNull();
	}

	[Fact]
	public void SerializeCustomRule_CidrSource_WritesSourceObject()
	{
		var rule = new TrafficShapingVpnExclusionsCustom
		{
			Destination = "203.0.113.0/24",
			Port = "443",
			Protocol = TrafficShapingVpnExclusionsCustomProtocol.Tcp,
			Source = CreateCidrSource()
		};

		_ = JsonConvert.SerializeObject(rule, _requestSettings).Should().Contain(CidrSourceJson);
	}

	[Fact]
	public void SerializeApplicationRule_CidrSource_WritesProtocolAndSourceObject()
	{
		var rule = new TrafficShapingVpnExclusionsApplication
		{
			Id = "meraki:layer7/application/1",
			Protocol = TrafficShapingVpnExclusionsCustomProtocol.Dns,
			Source = CreateCidrSource()
		};

		var json = JsonConvert.SerializeObject(rule, _requestSettings);

		_ = json.Should().Contain("\"protocol\":\"dns\"");
		_ = json.Should().Contain(CidrSourceJson);
	}

	[Fact]
	public void SerializeMajorApplicationRule_CidrSource_WritesSourceObject()
	{
		var rule = new TrafficShapingVpnExclusionsMajorApplication
		{
			Id = "meraki:vpnExclusion/application/1",
			Source = CreateCidrSource()
		};

		_ = JsonConvert.SerializeObject(rule, _requestSettings).Should().Contain(CidrSourceJson);
	}

	[Theory]
	[InlineData(typeof(Hub), nameof(Hub.Name), ApiAccess.Read)]
	[InlineData(typeof(SubnetNat), nameof(SubnetNat.Legacy), ApiAccess.Read)]
	[InlineData(typeof(SubnetNatLegacy), nameof(SubnetNatLegacy.OneToManyNat), ApiAccess.Read)]
	[InlineData(typeof(SubnetNatLegacyOneToManyNat), nameof(SubnetNatLegacyOneToManyNat.Enabled), ApiAccess.Read)]
	[InlineData(typeof(TrafficShapingVpnExclusionsApplication), nameof(TrafficShapingVpnExclusionsApplication.Protocol), ApiAccess.ReadWrite)]
	[InlineData(typeof(TrafficShapingVpnExclusionsApplication), nameof(TrafficShapingVpnExclusionsApplication.Source), ApiAccess.ReadWrite)]
	public void Property_HasExpectedApiAccess(Type type, string propertyName, ApiAccess expected)
		=> GetProperty(type, propertyName).GetCustomAttribute<ApiAccessAttribute>()!.ApiAccess.Should().Be(expected);

	[Fact]
	public void HubName_IsForeignKeyToNetwork()
		=> GetProperty(typeof(Hub), nameof(Hub.Name)).GetCustomAttribute<ApiForeignKeyAttribute>()!.ForeignType.Should().Be<Network>();

	[Fact]
	public void DeserializeSiteToSiteVpn_UnknownMember_Throws()
	{
		var act = () => Deserialize<SiteToSiteVpn>("{\"mode\":\"spoke\",\"hubs\":[{\"hubId\":\"N_1\",\"name\":\"Example hub\",\"notAMember\":true}]}");

		_ = act.Should().Throw<JsonSerializationException>().WithMessage("*notAMember*");
	}
}
