using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

internal class SPIisSmtpServer : SPMetabaseObject
{
	protected override string SchemaClassName
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	private object IPSecurity => string.Empty;

	public int InstanceId => int.Parse(base.RelativePath, NumberFormatInfo.InvariantInfo);

	public string FullyQualifiedDomainName => string.Empty;

	public string DropDirectory => string.Empty;

	public string ServerComment => string.Empty;

	public bool GrantByDefault
	{
		get
		{
			return (bool)GetProperty(IPSecurity, "GrantByDefault");
		}
		set
		{
			SetProperty(IPSecurity, "GrantByDefault", value);
		}
	}

	public StringCollection IPGrant
	{
		get
		{
			return GetStringCollection(IPSecurity, "IPGrant");
		}
		set
		{
			SetStringCollection(IPSecurity, "IPGrant", value);
		}
	}

	public StringCollection IPDeny
	{
		get
		{
			return GetStringCollection(IPSecurity, "IPDeny");
		}
		set
		{
			SetStringCollection(IPSecurity, "IPDeny", value);
		}
	}

	public StringCollection DomainGrant
	{
		get
		{
			return GetStringCollection(IPSecurity, "DomainGrant");
		}
		set
		{
			SetStringCollection(IPSecurity, "DomainGrant", value);
		}
	}

	public StringCollection DomainDeny
	{
		get
		{
			return GetStringCollection(IPSecurity, "DomainDeny");
		}
		set
		{
			SetStringCollection(IPSecurity, "DomainDeny", value);
		}
	}

	public SPIisSmtpServer(int instanceId)
		: base(new SPIisSmtpService(), instanceId.ToString(NumberFormatInfo.InvariantInfo))
	{
	}

	public static SPIisSmtpServer GetDefaultInstance()
	{
		try
		{
			SPIisSmtpServer sPIisSmtpServer = new SPIisSmtpServer(1);
			if (!sPIisSmtpServer.EventSinkIsOkay())
			{
				return null;
			}
			return sPIisSmtpServer;
		}
		catch (COMException ex)
		{
			if (ex.ErrorCode == -2147024893)
			{
				return null;
			}
			throw;
		}
	}

	private bool EventSinkIsOkay()
	{
		return false;
	}

	internal bool ConfigureSecurity(string[] allowedIPs)
	{
		if (GrantByDefault)
		{
			if (IPDeny.Count > 0 || DomainDeny.Count > 0)
			{
				return false;
			}
		}
		else if (DomainGrant.Count > 0)
		{
			return false;
		}
		if (allowedIPs == null || allowedIPs.Length == 0)
		{
			GrantByDefault = true;
		}
		else
		{
			GrantByDefault = false;
			StringCollection stringCollection = new StringCollection();
			foreach (string value in allowedIPs)
			{
				stringCollection.Add(value);
			}
			IPGrant = stringCollection;
		}
		Update();
		return true;
	}

	private static object GetProperty(object obj, string propName)
	{
		return obj.GetType().InvokeMember(propName, BindingFlags.GetProperty, null, obj, new object[0], CultureInfo.InvariantCulture);
	}

	private static void SetProperty(object obj, string propName, object val)
	{
		obj.GetType().InvokeMember(propName, BindingFlags.SetProperty, null, obj, new object[1] { val }, CultureInfo.InvariantCulture);
	}

	private static StringCollection GetStringCollection(object obj, string propName)
	{
		object[] array = (object[])GetProperty(obj, propName);
		StringCollection stringCollection = new StringCollection();
		object[] array2 = array;
		foreach (object obj2 in array2)
		{
			stringCollection.Add((string)obj2);
		}
		return stringCollection;
	}

	private static void SetStringCollection(object obj, string propName, StringCollection valStrings)
	{
		object[] array = new object[valStrings.Count];
		int num = 0;
		StringEnumerator enumerator = valStrings.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				array[num++] = current;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		try
		{
			SetProperty(obj, propName, array);
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException is ArgumentException)
			{
				switch (propName)
				{
				case "IPGrant":
				case "IPDeny":
					throw new ArgumentException(SPResource.GetString("IPGrantArgumentException"));
				default:
					throw;
				}
			}
			throw;
		}
	}

	public new void Update()
	{
	}
}
