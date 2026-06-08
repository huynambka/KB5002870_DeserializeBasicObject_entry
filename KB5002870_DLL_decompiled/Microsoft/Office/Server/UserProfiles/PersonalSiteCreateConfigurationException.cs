using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSiteCreateConfigurationException : PersonalSiteCreateException
{
	public enum ErrorType
	{
		LanguageNotInstalled = 1,
		ManagedPathNotExist = 2,
		SelfServiceSiteCreationNotEnabled = 3,
		Unknown = 0
	}

	public ErrorType Error
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PersonalSiteCreateConfigurationException()
	{
	}

	public PersonalSiteCreateConfigurationException(ErrorType errorType)
	{
	}

	public PersonalSiteCreateConfigurationException(string msg)
	{
	}

	public PersonalSiteCreateConfigurationException(string msg, ErrorType errorType)
	{
	}

	public PersonalSiteCreateConfigurationException(string msg, Exception e)
	{
	}

	public PersonalSiteCreateConfigurationException(string msg, Exception e, ErrorType errorType)
	{
	}

	protected PersonalSiteCreateConfigurationException(SerializationInfo i, StreamingContext c)
	{
	}
}
