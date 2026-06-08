using System;
using System.Diagnostics.Tracing;

namespace Microsoft.Office.Web.Common.Telemetry;

[EventSource(Name = "Microsoft-OfficeOnline-Telemetry-UserInfo")]
public class UserInfoEventSource : EventSource
{
	private static readonly UserInfoEventSource Singleton = new UserInfoEventSource();

	[NonEvent]
	public static void LogUserInfo(UserInfoData userInfoData)
	{
		if (!string.IsNullOrEmpty(userInfoData?.WacSessionId))
		{
			Singleton.WriteUserInfo(userInfoData.Time.ToString("o"), userInfoData.WacSessionId ?? "", userInfoData.UserId.GetJson() ?? "", userInfoData.OwnerId.GetJson() ?? "", userInfoData.HostAuthenticationId.GetJson() ?? "", userInfoData.CanonicalUserId ?? "", userInfoData.CanonicalUserIdField ?? "", userInfoData.CanonicalUserIdNamespace ?? "", userInfoData.AllowEarlyFeatures.ToString().ToUpperInvariant(), userInfoData.IsAnonymousUser.ToString().ToUpperInvariant(), userInfoData.IsBusinessUser.ToString().ToUpperInvariant(), userInfoData.IsEduUser.ToString().ToUpperInvariant());
		}
	}

	[Event(1, Version = 1, Level = EventLevel.Informational)]
	private unsafe void WriteUserInfo(string time, string wacSessionId, string userIdJson, string ownerIdJson, string hostAuthenticationIdJson, string canonicalUserId, string canonicalUserIdField, string canonicalUserIdNamespace, string allowEarlyFeatures, string isAnonymousUser, string isBusinessUser, string isEduUser)
	{
		EventData* ptr = stackalloc EventData[12];
		fixed (char* ptr2 = time)
		{
			fixed (char* ptr3 = wacSessionId)
			{
				fixed (char* ptr4 = userIdJson)
				{
					fixed (char* ptr5 = ownerIdJson)
					{
						fixed (char* ptr6 = hostAuthenticationIdJson)
						{
							fixed (char* ptr7 = canonicalUserId)
							{
								fixed (char* ptr8 = canonicalUserIdField)
								{
									fixed (char* ptr9 = canonicalUserIdNamespace)
									{
										fixed (char* ptr10 = allowEarlyFeatures)
										{
											fixed (char* ptr11 = isAnonymousUser)
											{
												fixed (char* ptr12 = isBusinessUser)
												{
													fixed (char* ptr13 = isEduUser)
													{
														ptr->DataPointer = (IntPtr)ptr2;
														checked
														{
															ptr->Size = (time.Length + 1) * 2;
															ptr[1].DataPointer = (IntPtr)ptr3;
															ptr[1].Size = (wacSessionId.Length + 1) * 2;
														}
														((EventData*)((byte*)ptr + checked((nint)2 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr4;
														((EventData*)((byte*)ptr + checked((nint)2 * unchecked((nint)sizeof(EventData)))))->Size = checked((userIdJson.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)3 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr5;
														((EventData*)((byte*)ptr + checked((nint)3 * unchecked((nint)sizeof(EventData)))))->Size = checked((ownerIdJson.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)4 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr6;
														((EventData*)((byte*)ptr + checked((nint)4 * unchecked((nint)sizeof(EventData)))))->Size = checked((hostAuthenticationIdJson.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)5 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr7;
														((EventData*)((byte*)ptr + checked((nint)5 * unchecked((nint)sizeof(EventData)))))->Size = checked((canonicalUserId.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)6 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr8;
														((EventData*)((byte*)ptr + checked((nint)6 * unchecked((nint)sizeof(EventData)))))->Size = checked((canonicalUserIdField.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)7 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr9;
														((EventData*)((byte*)ptr + checked((nint)7 * unchecked((nint)sizeof(EventData)))))->Size = checked((canonicalUserIdNamespace.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)8 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr10;
														((EventData*)((byte*)ptr + checked((nint)8 * unchecked((nint)sizeof(EventData)))))->Size = checked((allowEarlyFeatures.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)9 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr11;
														((EventData*)((byte*)ptr + checked((nint)9 * unchecked((nint)sizeof(EventData)))))->Size = checked((isAnonymousUser.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)10 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr12;
														((EventData*)((byte*)ptr + checked((nint)10 * unchecked((nint)sizeof(EventData)))))->Size = checked((isBusinessUser.Length + 1) * 2);
														((EventData*)((byte*)ptr + checked((nint)11 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr13;
														((EventData*)((byte*)ptr + checked((nint)11 * unchecked((nint)sizeof(EventData)))))->Size = checked((isEduUser.Length + 1) * 2);
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		WriteEventCore(1, 12, ptr);
	}
}
