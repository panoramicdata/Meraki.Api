namespace Meraki.Api.Data;

/// <summary>
/// An Umbrella protection policy available for applying on an SSID or Group Policy
/// </summary>
[DataContract]
public class NetworkUmbrellaPolicy
{
	/// <summary>
	/// Identifier of the Umbrella policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "policyId")]
	public string PolicyId { get; set; } = string.Empty;

	/// <summary>
	/// Name of the Umbrella policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Identifier for the organization
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "organizationId")]
	public string OrganizationId { get; set; } = string.Empty;

	/// <summary>
	/// Priority of the Umbrella policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "priority")]
	public int? Priority { get; set; }

	/// <summary>
	/// Whether the Umbrella policy is the default policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "isDefault")]
	public bool? IsDefault { get; set; }
}
