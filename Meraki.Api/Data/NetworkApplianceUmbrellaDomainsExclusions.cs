namespace Meraki.Api.Data;

/// <summary>
/// Domain names currently excluded from Umbrella DNS routing on an MX network
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaDomainsExclusions
{
	/// <summary>
	/// Domain names currently excluded from Umbrella DNS routing
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "domains")]
	public List<string> Domains { get; set; } = [];
}
