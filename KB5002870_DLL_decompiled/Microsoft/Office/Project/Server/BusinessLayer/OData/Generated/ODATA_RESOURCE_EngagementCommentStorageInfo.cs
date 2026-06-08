using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_EngagementCommentStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_EngagementCommentStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_EngagementCommentStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_EngagementComment", "MSP_EpmEngagementComments_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_CommentId",
			ColumnName = "CommentUID"
		}));
	}

	public override bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (base.TryGetColumnRef(propertyName, out sqlColumnRef))
		{
			return true;
		}
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(propertyName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_CommentId":
			sqlColumnRef = AddPropertyReference(propertyName, "CommentUID", "MSP_EpmEngagementComments_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementId":
			sqlColumnRef = AddPropertyReference(propertyName, "EngagementUID", "MSP_EpmEngagementComments_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementName":
			sqlColumnRef = AddPropertyReference(propertyName, "EngagementName", "MSP_EpmEngagementComments_UserView", null);
			break;
		case "ODATA_RESOURCE_CommentMessage":
			sqlColumnRef = AddPropertyReference(propertyName, "CommentMessage", "MSP_EpmEngagementComments_UserView", null);
			break;
		case "ODATA_RESOURCE_CommentCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_EpmEngagementComments_UserView", null);
			break;
		case "ODATA_RESOURCE_AuthorId":
			sqlColumnRef = AddPropertyReference(propertyName, "AuthorUID", "MSP_EpmEngagementComments_UserView", null);
			break;
		case "ODATA_RESOURCE_AuthorName":
			sqlColumnRef = AddPropertyReference(propertyName, "AuthorName", "MSP_EpmEngagementComments_UserView", null);
			break;
		default:
			sqlColumnRef = null;
			return false;
		}
		return true;
	}

	public override void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommentMessage", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommentCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AuthorId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AuthorName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		return JoinProvider.GetInstance();
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("EGMT_UID", "MSP_EpmEngagementRollup_UserView", null), BuildColumnReference("EngagementUID", "MSP_EpmEngagementComments_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmEngagementComments_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Engagement", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
