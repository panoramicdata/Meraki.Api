namespace Meraki.Api.Data;

/// <summary>
/// Umbrella protection state of an appliance network
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaProtection
{
	/// <summary>
	/// Umbrella configuration. Organization and origin IDs are null when protection is disabled
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "umbrella")]
	public NetworkApplianceUmbrellaProtectionUmbrella Umbrella { get; set; } = new();

	/// <summary>
	/// Whether Umbrella protection is enabled
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enabled")]
	public bool Enabled { get; set; }
}
