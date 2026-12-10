namespace Meraki.Api.Data;

/// <summary>
/// Request to create or update a rule in a NAC authorization policy
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleCreateUpdateRequest
{
	/// <summary>
	/// Name of Authorization rule
	/// </summary>
	[DataMember(Name = "name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Rank of Authorization rule
	/// </summary>
	[DataMember(Name = "rank")]
	public int Rank { get; set; }

	/// <summary>
	/// Enabled status of authorization rule. Default is False.
	/// </summary>
	[DataMember(Name = "enabled")]
	public bool? Enabled { get; set; }

	/// <summary>
	/// Source policy version of the policy set containing this rule
	/// </summary>
	[DataMember(Name = "sourcePolicyVersion")]
	public string? SourcePolicyVersion { get; set; }

	/// <summary>
	/// Authorization profile associated with the rule. Result is required.
	/// </summary>
	[DataMember(Name = "authorizationProfile")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfile AuthorizationProfile { get; set; } = new();

	/// <summary>
	/// Condition of Authorization rule
	/// </summary>
	[DataMember(Name = "condition")]
	public object? Condition { get; set; }
}
