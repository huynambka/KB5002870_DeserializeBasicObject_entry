using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[ClientCallableObjectFactory(ServerTypeId = "8C0B3D0A-9743-413A-856B-1E66948E5C76")]
internal sealed class SPComplianceObjectFactory : ClientCallableObjectFactory
{
	private const string Definition = "Definition";

	private const string Binding = "Binding";

	private const string Association = "Association";

	private const string Rule = "Rule";

	private const string Event = "Event";

	private const string ObjectIdSeperator = ":";

	private static readonly char[] ObjectIdSeperators = new char[1] { ":"[0] };

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override object GetObjectById(string objectId)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = null;
		string empty = string.Empty;
		try
		{
			if (string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("objectId");
			}
			string[] array = objectId.Split(ObjectIdSeperators, 2, StringSplitOptions.None);
			if (array.Length != 2)
			{
				throw new ArgumentException("objectId is of Invalid format");
			}
			val = SPContext.Current.Site.RootWeb;
			empty = array[0];
			if (string.IsNullOrEmpty(empty))
			{
				throw new SPException("Id Type is null");
			}
			Guid result = Guid.Empty;
			if (!Guid.TryParse(array[1], out result))
			{
				throw new SPException("Error reading Id");
			}
			object obj = null;
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(val);
			switch (empty)
			{
			case "Definition":
				obj = ((!(result == Guid.Empty)) ? sPPolicyStore.GetSPPolicyDefinition(result) : SPPolicyStore.CreatePolicyDefinition());
				break;
			case "Binding":
				obj = ((!(result == Guid.Empty)) ? sPPolicyStore.GetSPPolicyBinding(result) : SPPolicyStore.CreatePolicyBinding());
				break;
			case "Association":
				obj = ((!(result == Guid.Empty)) ? sPPolicyStore.GetSPPolicyAssociation(result) : SPPolicyStore.CreatePolicyAssociation());
				break;
			case "Rule":
				obj = ((!(result == Guid.Empty)) ? sPPolicyStore.GetPolicyRule(result) : SPPolicyStore.CreatePolicyRule());
				break;
			case "Event":
				obj = ((!(result == Guid.Empty)) ? sPPolicyStore.GetPolicyEvent(result) : SPPolicyStore.CreatePolicyEvent());
				break;
			}
			if (obj == null)
			{
				throw new SPException("Error creating the object from objectId");
			}
			return obj;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4297103u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPComplianceObjectFactory: Error creating object from objectId " + ex.ToString());
			throw;
		}
	}

	internal static string CreateObjectId(SPPolicyDefinition obj)
	{
		return CombineObjectId("Definition", obj.Identity.ToString());
	}

	internal static string CreateObjectId(SPPolicyBinding obj)
	{
		return CombineObjectId("Binding", obj.Identity.ToString());
	}

	internal static string CreateObjectId(SPPolicyAssociation obj)
	{
		return CombineObjectId("Association", obj.Identity.ToString());
	}

	internal static string CreateObjectId(SPPolicyRule obj)
	{
		return CombineObjectId("Rule", obj.Identity.ToString());
	}

	internal static string CreateObjectId(SPPolicyEvent obj)
	{
		return CombineObjectId("Event", obj.Id.ToString());
	}

	private static string CombineObjectId(string item1, string item2)
	{
		return string.Join(":", item1, item2);
	}
}
