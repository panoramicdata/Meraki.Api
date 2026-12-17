namespace Meraki.Api.Data;

/// <summary>
/// Major Application based VPN exclusion rules. Pass an empty array to clear existing rules.
/// </summary>
[DataContract]
public class TrafficShapingVpnExclusionsMajorApplication
{
	/// <summary>
	/// Application's Meraki ID.
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "id")]
	public string? Id { get; set; }

	/// <summary>
	/// Application's name.
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "name")]
	public string? Name { get; set; }

	/// <summary>
	/// Protocol. Valid values are 'any', 'dns', 'icmp', 'tcp', 'udp'
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "protocol")]
	public TrafficShapingVpnExclusionsCustomProtocol? Protocol { get; set; }

	/// <summary>
	/// Source for the VPN exclusion rule; same shape as a custom rule's source. In the beta Meraki OpenAPI spec only.
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "source")]
	public TrafficShapingVpnExclusionsCustomSource? Source { get; set; }
}
