namespace Meraki.Api.Data;

/// <summary>
/// A typed value in a NAC authorization profile
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleAuthorizationProfileValue
{
	/// <summary>
	/// The value
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "value")]
	public string Value { get; set; } = string.Empty;

	/// <summary>
	/// The value type, such as CONSTANT or DICTIONARY_ATTRIBUTE
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "type")]
	public string Type { get; set; } = string.Empty;
}
