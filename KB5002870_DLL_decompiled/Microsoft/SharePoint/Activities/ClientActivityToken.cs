using System;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal sealed class ClientActivityToken : ActivityToken
{
	private DateTime m_activityTime;

	private string m_activityId;

	public override object ActivityIdStart => m_activityId;

	public override DateTime ActivityTimeStart => m_activityTime;

	internal ClientActivityToken()
	{
		m_activityTime = ClientActivityAccessor.InvalidActivityTime;
		m_activityId = ClientActivityAccessor.InvalidActivityId;
	}

	internal ClientActivityToken(string token)
		: this()
	{
		ParseToken(token);
	}

	internal ClientActivityToken(DateTime time, string id)
	{
		m_activityTime = time;
		m_activityId = id;
	}

	internal ClientActivityToken(DateTime time)
		: this()
	{
		m_activityTime = time;
	}

	public override string ToString()
	{
		byte[] bytes = BitConverter.GetBytes(m_activityTime.ToBinary());
		byte[] bytes2 = Encoding.UTF8.GetBytes(m_activityId);
		return Convert.ToBase64String(bytes.Concat(bytes2).ToArray());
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
				if (array != null && array.Length == 44)
				{
					DateTime.FromBinary(BitConverter.ToInt64(array, 0));
					byte[] bytes = array.Skip(8).ToArray();
					Encoding.UTF8.GetString(bytes);
					result = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35726995u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Could not generate SPActivityToken object from string. Exception: {0}", ex.ToString());
			}
		}
		return result;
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
			byte[] bytes = array.Skip(8).ToArray();
			m_activityId = Encoding.UTF8.GetString(bytes);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35726996u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not generate token object from string", ex.ToString());
			throw new InvalidOperationException();
		}
	}
}
