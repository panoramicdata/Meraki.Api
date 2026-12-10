namespace Meraki.Api.Data;

/// <summary>
/// Request to add or remove one Umbrella policy on an MX network
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaPolicyRequest
{
	/// <summary>
	/// The Umbrella policy to add or remove
	/// </summary>
	[DataMember(Name = "policy")]
	public NetworkApplianceUmbrellaPolicyReference Policy { get; set; } = new();
}
