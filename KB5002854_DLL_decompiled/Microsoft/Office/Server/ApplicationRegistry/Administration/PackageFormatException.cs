using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PackageFormatException : Exception
{
	private ParseContext context;

	public ParseContext ParseContext => context;

	public PackageFormatException()
	{
	}

	public PackageFormatException(ParseContext context)
	{
		this.context = context;
	}

	public PackageFormatException(string message)
		: base(message)
	{
	}

	public PackageFormatException(string message, ParseContext context)
		: base(message)
	{
		this.context = context;
	}

	public PackageFormatException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public PackageFormatException(string message, Exception inner, ParseContext context)
		: base(message, inner)
	{
		this.context = context;
	}

	protected PackageFormatException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		this.context = (ParseContext)info.GetValue("context", typeof(ParseContext));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("context", this.context);
	}

	public override string ToString()
	{
		string text = "There was a fatal error when loading the metadata package: " + Message + "\n";
		if (context != null)
		{
			text += "Other warnings/errors up to this point:\n";
			string[] errors = context.Errors;
			foreach (string text2 in errors)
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
