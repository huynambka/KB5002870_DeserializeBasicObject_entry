using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.ClickPredict;

[Serializable]
public class ModelVersionException : ModelLoadException
{
	public int FileVersion { get; private set; }

	public ModelVersionException()
	{
	}

	public ModelVersionException(int version)
		: base(string.Format(CultureInfo.InvariantCulture, "Attempted to load an unsupported model version (0x{0:X}).", new object[1] { version }))
	{
		FileVersion = version;
	}

	public ModelVersionException(string message)
		: this(message, 0)
	{
	}

	public ModelVersionException(string message, int version)
		: base(message)
	{
		FileVersion = version;
	}

	public ModelVersionException(string message, Exception innerException)
		: this(message, innerException, 0)
	{
	}

	public ModelVersionException(string message, Exception innerException, int version)
		: base(message, innerException)
	{
		FileVersion = version;
	}

	protected ModelVersionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		FileVersion = info.GetInt32("FileVersion");
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("FileVersion", FileVersion);
		base.GetObjectData(info, context);
	}
}
