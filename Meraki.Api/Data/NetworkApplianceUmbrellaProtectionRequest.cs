namespace Meraki.Api.Data;

/// <summary>
/// Request to enable or disable Umbrella protection for an appliance network
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaProtectionRequest
{
	/// <summary>
	/// Enable or disable umbrella protection
	/// </summary>
	[DataMember(Name = "enabled")]
	public bool Enabled { get; set; }
}
