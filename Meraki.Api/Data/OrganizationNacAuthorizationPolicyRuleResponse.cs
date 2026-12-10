namespace Meraki.Api.Data;

/// <summary>
/// A NAC authorization rule as returned after it is created or updated
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleResponse
{
	/// <summary>
	/// ID of the authorization rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "ruleId")]
	public string RuleId { get; set; } = string.Empty;

	/// <summary>
	/// Authorization policy set associated to the rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "policyset")]
	public OrganizationNacAuthorizationPolicyRuleResponsePolicyset? Policyset { get; set; }

	/// <summary>
	/// Name of the authorization rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Enabled/Disabled status for an authorization rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enabled")]
	public bool Enabled { get; set; }

	/// <summary>
	/// Rank of an authorization rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "rank")]
	public int? Rank { get; set; }

	/// <summary>
	/// Authorization profile associated with the rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "authorizationProfile")]
	public object? AuthorizationProfile { get; set; }

	/// <summary>
	/// Condition of Authorization rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "condition")]
	public object? Condition { get; set; }
}
