using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class FilterDescriptorBuilder : MetadataObjectBuilder
{
	private static Type filterDescriptorType = typeof(FilterDescriptor);

	private static FieldInfo methodField = filterDescriptorType.GetField("method", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo filterTypeField = filterDescriptorType.GetField("filterType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo filterImplTypeField = filterDescriptorType.GetField("filterImplType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo filterFieldField = filterDescriptorType.GetField("filterField", BindingFlags.Instance | BindingFlags.NonPublic);

	internal FilterDescriptorBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject mo, MetadataObjectStruct mds)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected I4, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		FilterDescriptorStruct filterDescriptorStruct = mds as FilterDescriptorStruct;
		base.MaterializeInto(mo, filterDescriptorStruct);
		if (filterDescriptorStruct.MethodId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)mo, "MethodId", ExceptionHelper.Instance);
		}
		methodField.SetValue(mo, Method.GetById(filterDescriptorStruct.MethodId, mo.MetadataCatalog.MaterializerFactory));
		filterFieldField.SetValue(mo, filterDescriptorStruct.FilterField);
		FilterType filterType = filterDescriptorStruct.FilterType;
		filterTypeField.SetValue(mo, filterType);
		Type value = null;
		FilterType val = filterType;
		switch (val - 1)
		{
		case 0:
			value = typeof(ComparisonFilter);
			break;
		case 2:
			value = typeof(LastIdFilter);
			break;
		case 3:
			value = typeof(LimitFilter);
			break;
		case 4:
			value = typeof(PageNumberFilter);
			break;
		case 5:
			value = typeof(PasswordCredentialFilter);
			break;
		case 7:
			value = typeof(SsoTicketFilter);
			break;
		case 9:
			value = typeof(UserContextFilter);
			break;
		case 10:
			value = typeof(UsernameCredentialFilter);
			break;
		case 11:
			value = typeof(UserProfileFilter);
			break;
		case 12:
			value = typeof(WildcardFilter);
			break;
		case 13:
			value = typeof(InputFilter);
			break;
		case 15:
			value = typeof(InputOutputFilter);
			break;
		case 14:
			value = typeof(OutputFilter);
			break;
		case 17:
			value = typeof(BatchingTerminationFilter);
			break;
		case 16:
			value = typeof(BatchingFilter);
			break;
		case 8:
			value = typeof(TimestampFilter);
			break;
		case 18:
			value = typeof(UserCultureFilter);
			break;
		case 19:
			value = typeof(ActivityIdFilter);
			break;
		case 20:
			value = typeof(SortingFilter);
			break;
		}
		filterImplTypeField.SetValue(mo, value);
		ULS.SendTraceTag(962998892u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized FilterDescriptor fields");
	}
}
