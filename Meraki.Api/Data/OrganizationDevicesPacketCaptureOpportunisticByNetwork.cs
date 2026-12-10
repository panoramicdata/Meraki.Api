namespace Meraki.Api.Data;

/// <summary>
/// Opportunistic Pcap settings of a network
/// </summary>
[DataContract]
public class OrganizationDevicesPacketCaptureOpportunisticByNetwork
{
	/// <summary>
	/// Network details
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "network")]
	public OrganizationDevicesPacketCaptureOpportunisticByNetworkNetwork Network { get; set; } = new();

	/// <summary>
	/// Id of the network
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "networkId")]
	public string NetworkId { get; set; } = string.Empty;

	/// <summary>
	/// Name of the network
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// URL to the network's Proactive Pcap enablement page
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "url")]
	public string? Url { get; set; }

	/// <summary>
	/// Product type of the network (wireless or switch)
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "productType")]
	public string? ProductType { get; set; }

	/// <summary>
	/// Enablement settings
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enablement")]
	public OrganizationWirelessOpportunisticPcapEnablement Enablement { get; set; } = new();
}
