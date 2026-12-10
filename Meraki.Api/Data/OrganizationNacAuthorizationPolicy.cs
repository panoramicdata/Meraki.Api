namespace Meraki.Api.Data;

/// <summary>
/// A NAC authorization policy of an organization
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicy
{
	/// <summary>
	/// ID of the authorization policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "policyId")]
	public string PolicyId { get; set; } = string.Empty;

	/// <summary>
	/// Name of the authorization policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Enabled/Disabled status for an authorization policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enabled")]
	public bool Enabled { get; set; }

	/// <summary>
	/// Rank of an authorization policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "rank")]
	public int Rank { get; set; }

	/// <summary>
	/// Current version of the authorization policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "version")]
	public string Version { get; set; } = string.Empty;

	/// <summary>
	/// Rules associated to an authorization policy
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "rules")]
	public List<OrganizationNacAuthorizationPolicyRule> Rules { get; set; } = [];

	/// <summary>
	/// True if any of the condition contains invalid/outdated attribute values
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "hasOutdatedCondition")]
	public bool? HasOutdatedCondition { get; set; }

	/// <summary>
	/// Summary of the conditions of rules
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "conditionTags")]
	public List<string> ConditionTags { get; set; } = [];

	/// <summary>
	/// Condition of Authorization rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "condition")]
	public object? Condition { get; set; }
}
