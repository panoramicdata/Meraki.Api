namespace Meraki.Api.Data;

/// <summary>
/// A reference to an Umbrella policy by ID
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaPolicyReference
{
	/// <summary>
	/// Umbrella policy ID
	/// </summary>
	[DataMember(Name = "id")]
	public string Id { get; set; } = string.Empty;
}
