namespace Meraki.Api.Data;

/// <summary>
/// Source of a custom, application or major application VPN exclusion rule.
/// </summary>
[DataContract]
public class TrafficShapingVpnExclusionsCustomSource
{
	/// <summary>
	/// Source IP address in CIDR format. Use either 'cidr' or 'vlanId', but not both.
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "cidr")]
	public string? Cidr { get; set; }

	/// <summary>
	/// Source VLAN ID
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "vlanId")]
	public string? VlanId { get; set; }

	/// <summary>
	/// Source port
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "port")]
	public string? Port { get; set; }
}
