using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Library;

[DataContract]
public class ProjectPropertyValues
{
	[DataMember]
	public string TextValue { get; set; }

	[DataMember]
	public decimal NumericValue { get; set; }

	[DataMember]
	public DateTime DateTimeValue { get; set; }

	[DataMember]
	public int DurationValue { get; set; }

	[DataMember]
	public bool FlagValue { get; set; }

	[DataMember]
	public Guid CodeValue { get; set; }

	private static void CheckNullArg(object arg)
	{
		if (arg == null)
		{
			throw new ArgumentNullException("arg");
		}
	}

	public static string ToText(object arg)
	{
		CheckNullArg(arg);
		if (arg is string)
		{
			return (string)arg;
		}
		if (arg is ProjectPropertyValues)
		{
			return ((ProjectPropertyValues)arg).TextValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type {0} converting to {1}", new object[2]
		{
			arg.GetType(),
			typeof(string)
		}));
	}

	public static decimal ToNumeric(object arg)
	{
		CheckNullArg(arg);
		if (arg is decimal)
		{
			return (decimal)arg;
		}
		if (arg is ProjectPropertyValues)
		{
			return ((ProjectPropertyValues)arg).NumericValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type {0} converting to {1}", new object[2]
		{
			arg.GetType(),
			typeof(decimal)
		}));
	}

	public static DateTime ToDateTime(object arg)
	{
		CheckNullArg(arg);
		if (arg is DateTime)
		{
			return (DateTime)arg;
		}
		if (arg is ProjectPropertyValues)
		{
			return ((ProjectPropertyValues)arg).DateTimeValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type {0} converting to {1}", new object[2]
		{
			arg.GetType(),
			typeof(DateTime)
		}));
	}

	public static int ToDuration(object arg)
	{
		CheckNullArg(arg);
		if (arg is int)
		{
			return (int)arg;
		}
		if (arg is ProjectPropertyValues)
		{
			return ((ProjectPropertyValues)arg).DurationValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type {0} converting to {1}", new object[2]
		{
			arg.GetType(),
			typeof(int)
		}));
	}

	public static bool ToFlag(object arg)
	{
		CheckNullArg(arg);
		if (arg is bool)
		{
			return (bool)arg;
		}
		if (arg is ProjectPropertyValues)
		{
			return ((ProjectPropertyValues)arg).FlagValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type {0} converting to {1}", new object[2]
		{
			arg.GetType(),
			typeof(bool)
		}));
	}

	public static Guid ToCode(object arg)
	{
		CheckNullArg(arg);
		if (arg is Guid)
		{
			return (Guid)arg;
		}
		if (arg is ProjectPropertyValues)
		{
			return ((ProjectPropertyValues)arg).CodeValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type {0} converting to {1}", new object[2]
		{
			arg.GetType(),
			typeof(Guid)
		}));
	}
}
