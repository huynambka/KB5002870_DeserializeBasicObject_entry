using System;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.Cabinet;

[Serializable]
internal class CabinetException : IOException
{
	private static ResourceManager errorResources;

	private int error;

	private int errorCode;

	public int Error => error;

	public int ErrorCode => errorCode;

	internal static ResourceManager ErrorResources
	{
		get
		{
			if (errorResources == null)
			{
				errorResources = new ResourceManager(typeof(CabinetException).Namespace + ".Errors", typeof(CabinetException).Assembly);
			}
			return errorResources;
		}
	}

	public CabinetException(string message, Exception innerException)
		: this(0, 0, message, innerException)
	{
	}

	public CabinetException(string message)
		: this(0, 0, message, null)
	{
	}

	public CabinetException()
		: this(0, 0, null, null)
	{
	}

	internal CabinetException(int error, int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		this.error = error;
		this.errorCode = errorCode;
	}

	internal CabinetException(int error, int errorCode, string message)
		: this(error, errorCode, message, null)
	{
	}

	protected CabinetException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		error = info.GetInt32("cabError");
		errorCode = info.GetInt32("cabErrorCode");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("cabError", error);
		info.AddValue("cabErrorCode", errorCode);
		base.GetObjectData(info, context);
	}

	internal static string GetErrorMessage(int error, int errorCode, bool extracting)
	{
		int num = (extracting ? 2000 : 1000);
		string text = StringResourceManager.GetString("CabinetError" + checked(num + error).ToString(CultureInfo.InvariantCulture.NumberFormat));
		if (text == null)
		{
			text = StringResourceManager.GetString("CabinetError" + num.ToString(CultureInfo.InvariantCulture.NumberFormat));
		}
		if (errorCode != 0)
		{
			string text2 = StringResourceManager.GetString("CabinetError1");
			text = string.Format(CultureInfo.InvariantCulture, "{0} " + text2, new object[2] { text, errorCode });
		}
		return text;
	}
}
