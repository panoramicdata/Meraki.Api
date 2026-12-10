namespace Meraki.Api.Interfaces.General.Organizations;

/// <summary>
/// I Organizations Wireless Opportunistic Pcap
/// </summary>
public interface IOrganizationsWirelessOpportunisticPcap
{
	/// <summary>
	/// List the Opportunistic Pcap settings of an organization by network
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("getOrganizationWirelessOpportunisticPcapByNetwork")]
	[Get("/organizations/{organizationId}/wireless/opportunisticPcap/byNetwork")]
	[Obsolete("This route is not in Meraki's OpenAPI spec (GA 1.77.0, beta 1.77.0-beta.1). Use Organizations.Devices.PacketCapture.GetOrganizationDevicesPacketCaptureOpportunisticByNetworkAsync (GET /organizations/{organizationId}/devices/packetCapture/opportunistic/byNetwork).")]
	Task<List<OrganizationWirelessOpportunisticPcap>> GetOrganizationWirelessOpportunisticPcapByNetworkAsync(
		string organizationId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Check the Opportunistic Pcap license status of an organization by network
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("byOrganizationWirelessOpportunisticPcapLicenseNetwork")]
	[Get("/organizations/{organizationId}/wireless/opportunisticPcap/license/byNetwork")]
	Task<List<OrganizationWirelessOpportunisticPcapLicense>> GetOrganizationWirelessOpportunisticPcapLicenseByNetworkAsync(
		string organizationId,
		CancellationToken cancellationToken = default
	);
}
