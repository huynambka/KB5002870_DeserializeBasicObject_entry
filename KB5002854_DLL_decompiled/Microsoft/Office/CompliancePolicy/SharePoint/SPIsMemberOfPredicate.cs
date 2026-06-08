using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPIsMemberOfPredicate : IsMemberOfPredicate
{
	public SPIsMemberOfPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
	}

	public SPIsMemberOfPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: base(conditionData, creationContext, loader)
	{
	}

	public new static SPIsMemberOfPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new SPIsMemberOfPredicate(conditionData, creationContext, loader);
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		object obj = Property.GetValue(context);
		object obj2 = base.Value.GetValue(context);
		if (obj == null && obj2 == null)
		{
			ULS.SendTraceTag(19764436u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate evaluation returns true: null property value and null condition value from the evaluation context.");
			return true;
		}
		if (obj == null)
		{
			ULS.SendTraceTag(19707875u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPIsMemberOfPredicate evaluation returns false: null property value from the evaluation context.");
			return false;
		}
		if (obj2 == null)
		{
			ULS.SendTraceTag(19764437u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPIsMemberOfPredicate evaluation returns false: null condition value from the evaluation context.");
			return false;
		}
		if (!ValidateAndConvertRawValue(obj2, out var guidValueCollection, out var _))
		{
			throw new CompliancePolicyValidationException(string.Format(CultureInfo.InvariantCulture, "Rule '{0}' contains a malformated group Id.", new object[1] { context.CurrentRule.Name }));
		}
		if (!ValidateAndConvertRawValue(obj, out var guidValueCollection2, out var stringValueCollection2))
		{
			if (stringValueCollection2 == null || stringValueCollection2.Count == 0 || guidValueCollection2 == null || guidValueCollection2.Count > 0)
			{
				throw new CompliancePolicyValidationException(string.Format(CultureInfo.InvariantCulture, "Rule '{0}' contains at least one invalid property value '{1}'", new object[2]
				{
					context.CurrentRule.Name,
					Property.Name
				}));
			}
			ULS.SendTraceTag(19707904u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate evaluation: IsMemberShip check using user names");
			return IsMemberOf(((IEnumerable<string>)stringValueCollection2).Select((Func<string, object>)((string item) => item)).ToList(), guidValueCollection, context.SourceItem as SPListItemComplianceItem);
		}
		ULS.SendTraceTag(19707905u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate evaluation: IsMemberShip check using user Ids");
		return IsMemberOf(((IEnumerable<Guid>)guidValueCollection2).Select((Func<Guid, object>)((Guid item) => item)).ToList(), guidValueCollection, context.SourceItem as SPListItemComplianceItem);
	}

	internal static bool ValidateAndConvertRawValue(object rawValue, out List<Guid> guidValueCollection, out List<string> stringValueCollection)
	{
		bool result = true;
		stringValueCollection = new List<string>();
		guidValueCollection = new List<Guid>();
		if (Argument.IsTypeEquatable(rawValue.GetType()) || Argument.IsTypeEquatableCollection(rawValue.GetType()))
		{
			stringValueCollection = rawValue as List<string>;
			Guid result2;
			if (stringValueCollection == null)
			{
				stringValueCollection = new List<string>();
				string text = rawValue as string;
				stringValueCollection.Add(text);
				if (Guid.TryParse(text, out result2))
				{
					guidValueCollection.Add(result2);
				}
				else
				{
					result = false;
				}
			}
			else
			{
				foreach (string item in stringValueCollection)
				{
					if (Guid.TryParse(item, out result2))
					{
						guidValueCollection.Add(result2);
					}
					else
					{
						result = false;
					}
				}
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	internal static bool IsMemberOf(List<object> userIdsOrPrincipalNames, List<Guid> groupIds, SPListItemComplianceItem contextComplianceItem, DirectorySession directorySession = null)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		if (userIdsOrPrincipalNames.Count == 0 || groupIds.Count == 0)
		{
			ULS.SendTraceTag(19707909u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "IsMemberShip check returns false because either group or user list as input is empty. UserCount={0}; GroupCount={1}", userIdsOrPrincipalNames.Count, groupIds.Count);
			return false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(siteSubscriptionID: ((contextComplianceItem == null) ? ((Guid?)null) : SPComplianceUtility.GetTenantId(contextComplianceItem.ListItem.Web.Site)) ?? Guid.Empty, scenarioName: "SPIsMemberOfPredicate::IsMemberOf", startTag: TaggingUtilities.ReserveTag(19738649u), successTag: TaggingUtilities.ReserveTag(19738650u), unexpectedFailureTag: TaggingUtilities.ReserveTag(19738651u), userLogin: string.Empty, startCounter: null, successCounter: null, logType: (SPLogType)1);
		try
		{
			DirectorySession val = directorySession ?? Utility.OpenDirectorySessionWithDefaultServiceContext(contextComplianceItem.ListItem.Web.Site);
			if (val == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19764438u), "SPIsMemberOfPredicate::IsMemberOf: OpenDirectorySessionWithDefaultServiceContext returns DirectorySession as null.");
				return false;
			}
			UserRequestSchema val2 = new UserRequestSchema();
			((RequestSchema)val2).Properties.Add(DirectoryObject.BuiltInSchema.Properties.Id);
			((RequestSchema)val2).Properties.Add(DirectoryObject.BuiltInSchema.Properties.PrincipalName);
			ICollection<LinkRequestSchema> links = ((RequestSchema)val2).Links;
			LinkRequestSchema val3 = new LinkRequestSchema();
			val3.Name = User.BuiltInSchema.Links.Membership;
			val3.DirectoryObjectSubType = 2;
			val3.LoadAllLinks = true;
			val3.IncludeTotalCount = true;
			links.Add(val3);
			foreach (object userIdsOrPrincipalName in userIdsOrPrincipalNames)
			{
				if (userIdsOrPrincipalName == null)
				{
					ULS.SendTraceTag(21065933u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate::IsMemberOf: Skip null user.");
					continue;
				}
				IEnumerable<User> enumerable = null;
				RequestStatus val4;
				if (userIdsOrPrincipalName is string && !string.IsNullOrWhiteSpace((string)userIdsOrPrincipalName))
				{
					val4 = val.TryGetUsers((IEnumerable<KeyValuePair<string, object>>)new List<KeyValuePair<string, object>>
					{
						new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, userIdsOrPrincipalName)
					}, (MatchOption)0, (RequestSchema)(object)val2, ref enumerable);
				}
				else
				{
					if (!(userIdsOrPrincipalName is Guid) || !((Guid)userIdsOrPrincipalName != Guid.Empty))
					{
						ULS.SendTraceTag(21065934u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate::IsMemberOf: Skip malformatted user [{0}].", userIdsOrPrincipalName);
						continue;
					}
					val4 = val.TryGetUsers((IEnumerable<Guid>)new List<Guid> { (Guid)userIdsOrPrincipalName }, (RequestSchema)(object)val2, ref enumerable);
				}
				if (val4 != null && val4.RequestFailures != null && val4.RequestFailures.Count > 0)
				{
					ULS.SendTraceTag(21065935u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate::IsMemberOf: Skip user [{0}] which failed to query user object from directory. Failure: {1}", userIdsOrPrincipalName, val4.RequestFailures.First().Failure);
					continue;
				}
				if (enumerable == null || enumerable.Count() < 1 || enumerable.First() == null)
				{
					ULS.SendTraceTag(21065936u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate::IsMemberOf: Skip user [{0}] due to invalid user object returned from directory query.", userIdsOrPrincipalName);
					continue;
				}
				User val5 = enumerable.First();
				foreach (Guid groupId in groupIds)
				{
					if (val5.IsMemberOf(groupId))
					{
						ULS.SendTraceTag(21065937u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate::IsMemberOf: User [{0}] is a member of group [{1}].", val5.PrincipalName, groupId);
						sPReliabilityMonitor.Success();
						return true;
					}
				}
			}
			ULS.SendTraceTag(21065938u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPIsMemberOfPredicate::IsMemberOf: None of users is a member of any group. Users: [{0}] Groups:[{1}]", string.Join(";", userIdsOrPrincipalNames), string.Join(";", groupIds));
			sPReliabilityMonitor.Success();
			return false;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19738654u), string.Format(CultureInfo.InvariantCulture, "SPIsMemberOfPredicate::IsMemberOf: Failed with Exception: {0}", new object[1] { ex }));
			throw;
		}
	}
}
