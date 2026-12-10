namespace Meraki.Api.Data;

/// <summary>
/// Network details of an Opportunistic Pcap settings entry
/// </summary>
[DataContract]
public class OrganizationDevicesPacketCaptureOpportunisticByNetworkNetwork
{
	/// <summary>
	/// Id of the network
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "id")]
	public string Id { get; set; } = string.Empty;

	/// <summary>
	/// Name of the network
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string? Name { get; set; }
}
