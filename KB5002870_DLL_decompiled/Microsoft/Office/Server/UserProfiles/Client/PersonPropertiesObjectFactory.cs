using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles.Client;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PersonPropertiesObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetPersonPropertiesCanonicalId(PersonProperties person)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
