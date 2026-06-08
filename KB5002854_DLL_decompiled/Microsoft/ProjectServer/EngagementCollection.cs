using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public abstract class EngagementCollection : PJClientCallable, IEnumerable<Engagement>, IEnumerable
{
	internal const string UrlSegment = "Engagements";

	protected Lazy<EngagementDataSet> EngagementData { get; set; }

	private Lazy<Dictionary<Guid, Engagement>> EngagementsById { get; set; }

	internal abstract Uri UrlPath { get; }

	protected abstract IEnumerable<string> EditableSchedulingScalarColumnNames { get; }

	protected EngagementCollection()
	{
		Func<EngagementDataSet> valueFactory = delegate
		{
			EngagementDataSet engagementDataSet = RetrieveEngagementData();
			MakeScalarSchedulingColumnsReadWrite(engagementDataSet);
			return engagementDataSet;
		};
		EngagementData = new Lazy<EngagementDataSet>(valueFactory);
		InitializeEngagementLookup();
	}

	internal abstract EngagementDataSet RetrieveEngagementData();

	protected abstract Engagement CreateEngagement(EngagementDataSet.EngagementsRow row);

	public abstract void Update();

	public virtual bool Remove(Engagement engagement)
	{
		EngagementDataSet.EngagementsRow engagementsRow = EngagementData.Value.Engagements.FindByEGMT_UID(engagement.ClientId);
		if (engagementsRow != null)
		{
			engagementsRow.Delete();
			if (EngagementsById.IsValueCreated)
			{
				EngagementsById.Value.Remove(engagement.ClientId);
			}
		}
		return engagementsRow != null;
	}

	private EngagementDataSet.EngagementsRow CreateEngagementRow(EngagementCreationInformation parameters)
	{
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		if (parameters.ProjectId == default(Guid))
		{
			throw new PJClientCallableException(PSErrorID.ProjectIDInvalid, "Must specify a project when creating an engagement.");
		}
		if (parameters.ResourceId == default(Guid))
		{
			throw new PJClientCallableException(PSErrorID.ResourceUIDInvalid, "Must specify a resource when creating an engagement.");
		}
		EngagementDataSet.EngagementsRow engagementsRow = (flag ? null : EngagementData.Value.Engagements.FindByEGMT_UID(parameters.Id));
		if (engagementsRow != null)
		{
			throw new PJClientCallableException(PSErrorID.EngagementUidInvalid, string.Concat("Engagement ", parameters.Id, " already exists."));
		}
		engagementsRow = EngagementData.Value.Engagements.NewEngagementsRow();
		engagementsRow.EGMT_UID = parameters.Id;
		engagementsRow.PROJ_UID = parameters.ProjectId;
		engagementsRow.RES_UID = parameters.ResourceId;
		engagementsRow.STATUS = (byte)parameters.Status;
		if (!string.IsNullOrWhiteSpace(parameters.Description))
		{
			engagementsRow.EGMT_NAME = parameters.Description;
		}
		EngagementData.Value.Engagements.AddEngagementsRow(engagementsRow);
		return engagementsRow;
	}

	protected Engagement MakeEngagementObject(EngagementCreationInformation parameters)
	{
		EngagementDataSet.EngagementsRow row = CreateEngagementRow(parameters);
		if (!EngagementsById.Value.TryGetValue(parameters.Id, out var value))
		{
			value = CreateEngagement(row);
			EngagementsById.Value.Add(value.Id, value);
		}
		return value;
	}

	protected void MakeScalarSchedulingColumnsReadWrite(EngagementDataSet eds)
	{
		if (EditableSchedulingScalarColumnNames != null)
		{
			EditableSchedulingScalarColumnNames.Apply(delegate(string colName)
			{
				eds.Engagements.Columns[colName].ReadOnly = false;
			});
		}
	}

	protected Engagement GetByGuid(Guid uid)
	{
		if (EngagementsById.Value.TryGetValue(uid, out var value))
		{
			return value;
		}
		return null;
	}

	protected void InitializeEngagementLookup()
	{
		EngagementsById = new Lazy<Dictionary<Guid, Engagement>>(() => EngagementData.Value.Engagements.OfType<EngagementDataSet.EngagementsRow>().ToDictionary((EngagementDataSet.EngagementsRow e) => e.EGMT_UID, (EngagementDataSet.EngagementsRow e) => CreateEngagement(e)));
	}

	protected void InitializeEngagementLookupWithError()
	{
		EngagementsById = new Lazy<Dictionary<Guid, Engagement>>(delegate
		{
			throw new PJClientCallableException("Previous update succeeded, but updated data is not available. Please retry.");
		});
	}

	protected TrackedUpdatesInfo<Guid>[] GetAndValidateTrackedUpdates()
	{
		return (from egmt in EngagementsById.Value.Values
			where egmt.HasUpdates
			select egmt.UpdateSummary).Apply(delegate(TrackedUpdatesInfo<Guid> upd)
		{
			ValidateUpdate(upd);
		}).ToArray();
	}

	internal static void MergeUpdatesIntoEngagementsData(EngagementDataSet mergeData, EngagementDataSet mergeInto)
	{
		mergeInto.AcceptChanges();
		mergeInto.Merge(mergeData);
	}

	internal static void ValidateUpdate(TrackedUpdatesInfo<Guid> update)
	{
		PropertyUpdate propUpd;
		if (update.Updates.LastOrDefault() as EngagementTimephasedUpdate != null && update.Updates.Take(2).Any((TrackedUpdate upd) => (propUpd = upd as PropertyUpdate) != null && propUpd.PropertyName != "RES_UID"))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Cannot edit timephased values and scalar values on a single engagement in the same update. EngagementUid: {0}", new object[1] { update.UpdateTrackingId });
			throw new PJClientCallableException(message, new NotSupportedException(message));
		}
	}

	public IEnumerator<Engagement> GetEnumerator()
	{
		return EngagementsById.Value.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
