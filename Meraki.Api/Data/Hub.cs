namespace Meraki.Api.Data;

/// <summary>
/// Hub
/// </summary>
[DataContract]
public class Hub
{
	/// <summary>
	/// The network ID of the hub.
	/// </summary>
	[ApiForeignKey(typeof(Network))]
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "hubId")]
	public string HubId { get; set; } = string.Empty;

	/// <summary>
	/// Only valid in 'spoke' mode. Indicates whether default route traffic should be sent to this hub.
	/// </summary>
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "useDefaultRoute")]
	public bool? UseDefaultRoute { get; set; }

	/// <summary>
	/// The VRFs associated with the hub. Undocumented property, observed in responses only.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "vrfs")]
	public List<HubVrf>? Vrfs { get; set; }

	/// <summary>
	/// The name of the hub network. Returned in responses only.
	/// </summary>
	[ApiForeignKey(typeof(Network))]
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string? Name { get; set; }
}
