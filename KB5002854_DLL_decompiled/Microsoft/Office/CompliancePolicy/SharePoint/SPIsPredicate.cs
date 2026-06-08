using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPIsPredicate : IsPredicate
{
	public SPIsPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
	}

	public SPIsPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	internal new static SPIsPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new SPIsPredicate(conditionData, creationContext, loader);
	}

	internal override List<string> ConvertToWorkloadComparableValues(List<string> conditionValues)
	{
		if (Property.Name.Equals("Item.SharedBy"))
		{
			List<string> list = ConvertToUPN(conditionValues);
			base.Value = BuildValue(list);
			return list;
		}
		return conditionValues;
	}

	internal List<string> ConvertToUPN(List<string> entries, DirectorySession directorySession = null)
	{
		SPSite spSite = default(SPSite);
		ref SPSite reference = ref spSite;
		object workloadContext = base.WorkloadContext;
		reference = (SPSite)((workloadContext is SPSite) ? workloadContext : null);
		Guid? guid = ((spSite == null) ? ((Guid?)null) : SPComplianceUtility.GetTenantId(spSite));
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("SPIsPredicate::ConvertToUPN", TaggingUtilities.ReserveTag(19738641u), TaggingUtilities.ReserveTag(19738642u), TaggingUtilities.ReserveTag(19738643u), string.Empty, guid ?? Guid.Empty, null, null, (SPLogType)1);
		try
		{
			List<Guid> userIds = new List<Guid>(entries.Count);
			foreach (string entry in entries)
			{
				if (Guid.TryParse(entry, out var result))
				{
					userIds.Add(result);
					continue;
				}
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19738644u), string.Format(CultureInfo.InvariantCulture, "SPIsPredicate::ConvertToUPN: Malformatted AAD user Id [{0}].", new object[1] { entry }));
			}
			List<string> convertedUsers = new List<string>(entries.Count);
			if (userIds.Count > 0)
			{
				try
				{
					GrayException.MapAndReportGrayExceptions(delegate
					{
						//IL_013f: Expected O, but got Unknown
						//IL_0049: Unknown result type (might be due to invalid IL or missing references)
						//IL_004f: Expected O, but got Unknown
						try
						{
							DirectorySession val = directorySession ?? Utility.OpenDirectorySessionWithDefaultServiceContext(spSite);
							if (val == null)
							{
								monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19764435u), "SPIsPredicate::ConvertToUPN: OpenDirectorySessionWithDefaultServiceContext returns DirectorySession as null.");
							}
							else
							{
								UserRequestSchema val2 = new UserRequestSchema();
								((RequestSchema)val2).Properties.Add(DirectoryObject.BuiltInSchema.Properties.PrincipalName);
								IEnumerable<User> enumerable = default(IEnumerable<User>);
								RequestStatus val3 = val.TryGetUsers((IEnumerable<Guid>)userIds, (RequestSchema)(object)val2, ref enumerable);
								if (enumerable != null && (val3.RequestFailures == null || val3.RequestFailures.Count == 0))
								{
									convertedUsers = enumerable.Select((User item) => item.PrincipalName).ToList();
									monitor.Success();
								}
								else
								{
									AggregateException ex3 = new AggregateException(val3.RequestFailures.Select((RequestFailure f) => f.Failure));
									monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19738645u), string.Format(CultureInfo.InvariantCulture, "SPIsPredicate::ConvertToUPN: DirectorySession.TryGetUsers failed with RequestFailure: {0}", new object[1] { ex3 }));
								}
							}
						}
						catch (FederatedDirectoryException ex4)
						{
							FederatedDirectoryException ex5 = ex4;
							monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19738646u), string.Format(CultureInfo.InvariantCulture, "SPIsPredicate::ConvertToUPN: Failed with FederatedDirectoryException: {0}", new object[1] { ex5 }));
						}
					});
				}
				catch (GrayException ex)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19738647u), string.Format(CultureInfo.InvariantCulture, "SPIsPredicate::ConvertToUPN: Failed with GrayException: {0}", new object[1] { ex }));
				}
			}
			return (convertedUsers.Count > 0) ? convertedUsers : entries;
		}
		catch (Exception ex2)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19738648u), string.Format(CultureInfo.InvariantCulture, "SPIsPredicate::ConvertToUPN: Failed with Exception: {0}", new object[1] { ex2 }));
			throw;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}
}
