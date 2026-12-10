namespace Meraki.Api.Data;

/// <summary>
/// An Umbrella organization or origin ID
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaProtectionUmbrellaReference
{
	/// <summary>
	/// The ID, or null when protection is disabled
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "id")]
	public string? Id { get; set; }
}
