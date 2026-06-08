using System;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal sealed class SPActivityToken : ActivityToken
{
	private DateTime m_activityTime;

	private long m_activityId;

	public override object ActivityIdStart => m_activityId;

	public override DateTime ActivityTimeStart => m_activityTime;

	internal SPActivityToken()
	{
		m_activityTime = SPActivityAccessor.InvalidActivityTime;
		m_activityId = SPActivityAccessor.InvalidActivityId;
	}

	internal SPActivityToken(string token)
		: this()
	{
		ParseToken(token);
	}

	internal SPActivityToken(SPActivity activity)
	{
		m_activityTime = activity.Time;
		m_activityId = activity.Id;
	}

	internal SPActivityToken(DateTime time, long id)
	{
		m_activityTime = time;
		m_activityId = id;
	}

	public override string ToString()
	{
		byte[] bytes = BitConverter.GetBytes(m_activityTime.ToBinary());
		byte[] bytes2 = BitConverter.GetBytes(m_activityId);
		return Convert.ToBase64String(bytes.Concat(bytes2).ToArray());
	}

	private void ParseToken(string token)
	{
		try
		{
			if (string.IsNullOrEmpty(token))
			{
				throw new ArgumentNullException("token");
			}
			byte[] array = Convert.FromBase64String(token);
			m_activityTime = DateTime.FromBinary(BitConverter.ToInt64(array, 0));
			byte[] value = array.Skip(8).ToArray();
			m_activityId = BitConverter.ToInt64(value, 0);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20300752u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not generate token object from string", ex.ToString());
			throw new InvalidOperationException();
		}
	}

	internal static bool IsValid(ref string token, bool isUrlSafe)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(token))
		{
			try
			{
				if (isUrlSafe)
				{
					token = ActivityUtils.FromUrlSafe(token);
				}
				byte[] array = Convert.FromBase64String(token);
				if (array != null && array.Length == 16)
				{
					DateTime.FromBinary(BitConverter.ToInt64(array, 0));
					byte[] value = array.Skip(8).ToArray();
					BitConverter.ToInt64(value, 0);
					result = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21500234u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Could not generate SPActivityToken object from string. Exception: {0}", ex.ToString());
			}
		}
		return result;
	}
}
