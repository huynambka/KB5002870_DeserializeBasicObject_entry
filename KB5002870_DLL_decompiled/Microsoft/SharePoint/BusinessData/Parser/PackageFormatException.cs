using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PackageFormatException : Exception
{
	private string[] errors;

	private string serverStackTrace;

	internal virtual PackageFormatExceptionState State
	{
		get
		{
			PackageFormatExceptionState packageFormatExceptionState = new PackageFormatExceptionState();
			FillState(packageFormatExceptionState);
			return packageFormatExceptionState;
		}
	}

	public string ServerStackTrace
	{
		get
		{
			return serverStackTrace;
		}
		set
		{
			serverStackTrace = value;
		}
	}

	public string[] Errors => errors;

	public PackageFormatException()
	{
	}

	internal PackageFormatException(PackageFormatExceptionState state)
		: base(state.Message)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		errors = state.ParseErrors;
		serverStackTrace = state.ServerStackTrace;
	}

	internal PackageFormatException(PackageFormatExceptionState state, Exception innerException)
		: base(state.Message, innerException)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		errors = state.ParseErrors;
		serverStackTrace = state.ServerStackTrace;
	}

	public PackageFormatException(ParseContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		errors = context.Errors;
	}

	public PackageFormatException(string message)
		: base(message)
	{
	}

	public PackageFormatException(string message, ParseContext context)
		: base(message)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		errors = context.Errors;
	}

	public PackageFormatException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public PackageFormatException(string message, Exception inner, ParseContext context)
		: base(message, inner)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		errors = context.Errors;
	}

	protected PackageFormatException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		errors = (string[])info.GetValue("errors", typeof(string[]));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("errors", errors);
	}

	internal virtual void FillState(PackageFormatExceptionState state)
	{
		state.Message = Message;
		state.ParseErrors = errors;
		state.ServerStackTrace = StackTrace;
		if (base.InnerException != null)
		{
			if (!(base.InnerException is MetadataException ex))
			{
				string message = Resources.ResourceManager.GetString("ApplicationRegistry_BdcException_GenericError");
				state.SerializedInnerSystemException = new MetadataException(message, base.InnerException).State;
			}
			else
			{
				state.SerializedInnerSystemException = ex.State;
			}
		}
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	public override string ToString()
	{
		string text = "There was a fatal error when loading the metadata package: " + Message + "\n";
		if (errors != null)
		{
			text += "Other warnings/errors up to this point:\n";
			string[] array = errors;
			foreach (string text2 in array)
			{
				text = text + text2 + "\n";
			}
			text += "\n";
		}
		text = text + "\nStack Trace:\n" + StackTrace + "\n";
		if (base.InnerException != null)
		{
			text += "\n------------------------\n";
			text += "Inner Exception: \n";
			text = text + base.InnerException.ToString() + "\n";
		}
		return text;
	}
}
