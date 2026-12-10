namespace Meraki.Api.Data;

/// <summary>
/// The MX network to which Umbrella policies are applied
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaPoliciesNetwork
{
	/// <summary>
	/// MX Network ID
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "id")]
	public string Id { get; set; } = string.Empty;

	/// <summary>
	/// MX Network name (returned by the organization-wide byNetwork list)
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string? Name { get; set; }
}
