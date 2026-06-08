using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Identifier : MetadataObject
{
	internal const string EntityIdFieldName = "entityId";

	internal const string IdentifierTypeFieldName = "identifierType";

	internal const string OrdinalNumberFieldName = "ordinalNumber";

	private static IIdentifierMaterializer identifierMaterializer = MaterializerFactory.CreateIdentifierMaterializer();

	private static IEntityMaterializer entityMaterializer = MaterializerFactory.CreateEntityMaterializer();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type identifierType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte ordinalNumber;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint entityId;

	public Type IdentifierType => identifierType;

	public byte OrdinalNumber => ordinalNumber;

	internal Identifier()
	{
		Initialize();
	}

	public static Identifier GetById(uint metadataObjectId)
	{
		PortalLog.EnterFunctionTag(925986918u, ULSCat.msoulscat_SPS_BusinessData, "Identifier.GetById");
		Identifier result = (Identifier)identifierMaterializer.GetById(metadataObjectId);
		PortalLog.LeaveFunctionTag(925986919u, ULSCat.msoulscat_SPS_BusinessData, "Identifier.GetById");
		return result;
	}

	public Entity GetEntity()
	{
		PortalLog.EnterFunctionTag(925986920u, ULSCat.msoulscat_SPS_BusinessData, "Identifier.GetEntity");
		Entity result = (Entity)entityMaterializer.GetById(entityId);
		PortalLog.LeaveFunctionTag(925986921u, ULSCat.msoulscat_SPS_BusinessData, "Identifier.GetEntity");
		return result;
	}

	protected new void Initialize()
	{
		entityId = 0u;
		identifierType = null;
		ordinalNumber = 0;
	}
}
