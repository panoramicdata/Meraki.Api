namespace Meraki.Api.Data;

/// <summary>
/// Air Marshal scan settings - Undocumented, observed in responses only
/// </summary>
[DataContract]
public class AirMarshalSettingsScan
{
	/// <summary>
	/// Whether the scan is enabled. Only false has been observed.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enabled")]
	public bool? Enabled { get; set; }

	/// <summary>
	/// The scan days. Only an empty list has been observed, so the element type is undocumented and assumed to be a string.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "days")]
	public List<string>? Days { get; set; }

	/// <summary>
	/// The scan time. Only 0 has been observed, and the units are undocumented.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "time")]
	public int? Time { get; set; }
}
