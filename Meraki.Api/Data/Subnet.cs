namespace Meraki.Api.Data;

/// <summary>
/// Subnet
/// </summary>
[DataContract]
public class Subnet
{
	/// <summary>
	/// The CIDR notation subnet used within the VPN
	/// </summary>
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "localSubnet")]
	public string LocalSubnet { get; set; } = string.Empty;

	/// <summary>
	/// Indicates the presence of the subnet in the VPN
	/// </summary>
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "useVpn")]
	public bool UseVpn { get; set; }

	/// <summary>
	/// Undocumented - 2025-01-13
	/// </summary>
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "nat")]
	public SubnetNat? Nat { get; set; }

	/// <summary>
	/// The name of the subnet. Undocumented property, observed in responses only.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string? Name { get; set; }

	/// <summary>
	/// The type of the subnet. Observed values are 'vlan', 'route' and 'anyconnectVpn'.
	/// Undocumented property, observed in responses only.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "type")]
	public string? Type { get; set; }

	/// <summary>
	/// The VRF of the subnet. Undocumented property, observed in responses only, and only as null.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "vrf")]
	public SubnetVrf? Vrf { get; set; }

	/// <summary>
	/// The addresses of the subnet. Undocumented property, observed in responses only.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "addresses")]
	public List<SubnetAddress>? Addresses { get; set; }
}
