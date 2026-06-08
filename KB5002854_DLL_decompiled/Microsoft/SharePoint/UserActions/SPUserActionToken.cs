using System;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.UserActions;

internal class SPUserActionToken
{
	public int Id { get; private set; }

	public DateTime Time { get; private set; }

	public SPUserActionToken(SPUserAction action)
	{
		Id = action.Principal.PrincipalId;
		Time = action.Time;
	}

	public SPUserActionToken(int id, DateTime time)
	{
		Id = id;
		Time = time;
	}

	private SPUserActionToken()
	{
	}

	public override string ToString()
	{
		byte[] bytes = BitConverter.GetBytes(Id);
		byte[] bytes2 = BitConverter.GetBytes(Time.ToBinary());
		return Convert.ToBase64String(bytes.Concat(bytes2).ToArray());
	}

	public static SPUserActionToken FromString(string token)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			return null;
		}
		SPUserActionToken result = null;
		try
		{
			byte[] value = Convert.FromBase64String(token);
			int id = BitConverter.ToInt32(value, 0);
			DateTime time = DateTime.FromBinary(BitConverter.ToInt64(value, 4));
			SPUserActionToken sPUserActionToken = new SPUserActionToken();
			sPUserActionToken.Id = id;
			sPUserActionToken.Time = time;
			result = sPUserActionToken;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654285u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not generate token object from string. {0}", ex);
		}
		return result;
	}
}
