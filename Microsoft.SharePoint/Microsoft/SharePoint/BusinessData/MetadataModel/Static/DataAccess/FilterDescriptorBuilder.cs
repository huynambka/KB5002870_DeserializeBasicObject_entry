using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003823 RID: 14371
	internal class FilterDescriptorBuilder : MetadataObjectBuilder
	{
		// Token: 0x06021291 RID: 135825 RVA: 0x00B811C3 File Offset: 0x00B7F3C3
		internal FilterDescriptorBuilder()
		{
		}

		// Token: 0x06021292 RID: 135826 RVA: 0x00B811CC File Offset: 0x00B7F3CC
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject mo, MetadataObjectStruct mds)
		{
			FilterDescriptorStruct filterDescriptorStruct = mds as FilterDescriptorStruct;
			base.MaterializeInto(mo, filterDescriptorStruct);
			if (filterDescriptorStruct.MethodId < 1U)
			{
				throw new InvalidMetadataObjectException(mo, "MethodId", ExceptionHelper.Instance);
			}
			FilterDescriptorBuilder.methodField.SetValue(mo, Method.GetById(filterDescriptorStruct.MethodId, mo.MetadataCatalog.MaterializerFactory));
			FilterDescriptorBuilder.filterFieldField.SetValue(mo, filterDescriptorStruct.FilterField);
			FilterType filterType = filterDescriptorStruct.FilterType;
			FilterDescriptorBuilder.filterTypeField.SetValue(mo, filterType);
			Type type = null;
			switch (filterType)
			{
			case FilterType.Comparison:
				type = typeof(ComparisonFilter);
				break;
			case FilterType.LastId:
				type = typeof(LastIdFilter);
				break;
			case FilterType.Limit:
				type = typeof(LimitFilter);
				break;
			case FilterType.PageNumber:
				type = typeof(PageNumberFilter);
				break;
			case FilterType.Password:
				type = typeof(PasswordCredentialFilter);
				break;
			case FilterType.SsoTicket:
				type = typeof(SsoTicketFilter);
				break;
			case FilterType.Timestamp:
				type = typeof(TimestampFilter);
				break;
			case FilterType.UserContext:
				type = typeof(UserContextFilter);
				break;
			case FilterType.Username:
				type = typeof(UsernameCredentialFilter);
				break;
			case FilterType.UserProfile:
				type = typeof(UserProfileFilter);
				break;
			case FilterType.Wildcard:
				type = typeof(WildcardFilter);
				break;
			case FilterType.Input:
				type = typeof(InputFilter);
				break;
			case FilterType.Output:
				type = typeof(OutputFilter);
				break;
			case FilterType.InputOutput:
				type = typeof(InputOutputFilter);
				break;
			case FilterType.Batching:
				type = typeof(BatchingFilter);
				break;
			case FilterType.BatchingTermination:
				type = typeof(BatchingTerminationFilter);
				break;
			case FilterType.UserCulture:
				type = typeof(UserCultureFilter);
				break;
			case FilterType.ActivityId:
				type = typeof(ActivityIdFilter);
				break;
			case FilterType.Sorting:
				type = typeof(SortingFilter);
				break;
			}
			FilterDescriptorBuilder.filterImplTypeField.SetValue(mo, type);
			ULS.SendTraceTag(962998892U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized FilterDescriptor fields");
		}

		// Token: 0x0401AE57 RID: 110167
		private static Type filterDescriptorType = typeof(FilterDescriptor);

		// Token: 0x0401AE58 RID: 110168
		private static FieldInfo methodField = FilterDescriptorBuilder.filterDescriptorType.GetField("method", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE59 RID: 110169
		private static FieldInfo filterTypeField = FilterDescriptorBuilder.filterDescriptorType.GetField("filterType", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE5A RID: 110170
		private static FieldInfo filterImplTypeField = FilterDescriptorBuilder.filterDescriptorType.GetField("filterImplType", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE5B RID: 110171
		private static FieldInfo filterFieldField = FilterDescriptorBuilder.filterDescriptorType.GetField("filterField", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
