namespace Meraki.Api.Data;

/// <summary>
/// Umbrella configuration of an appliance network
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaProtectionUmbrella
{
	/// <summary>
	/// Umbrella organization details
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "organization")]
	public NetworkApplianceUmbrellaProtectionUmbrellaReference Organization { get; set; } = new();

	/// <summary>
	/// The Umbrella origin representing this network's DNS routing entry in the Umbrella console
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "origin")]
	public NetworkApplianceUmbrellaProtectionUmbrellaReference Origin { get; set; } = new();
}
