namespace Meraki.Api.Data;

/// <summary>
/// A rule of a NAC authorization policy
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRule
{
	/// <summary>
	/// ID of the rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "ruleId")]
	public string RuleId { get; set; } = string.Empty;

	/// <summary>
	/// Name of a rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Rank of the rule. Null for the built-in default rule, which always evaluates last.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "rank")]
	public int? Rank { get; set; }

	/// <summary>
	/// Enabled status of a rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enabled")]
	public bool Enabled { get; set; }

	/// <summary>
	/// Authorization profile associated with the rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "authorizationProfile")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfile AuthorizationProfile { get; set; } = new();

	/// <summary>
	/// True if the rule's SmartPort profile is no longer selectable in the organization
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "smartPortStale")]
	public bool? SmartPortStale { get; set; }
}
