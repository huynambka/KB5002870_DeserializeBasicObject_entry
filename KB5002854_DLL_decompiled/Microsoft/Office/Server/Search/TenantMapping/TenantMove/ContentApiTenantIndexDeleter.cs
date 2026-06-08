using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Ceres.External.ContentApi;
using Microsoft.Ceres.External.ContentApi.DocumentFeeder;
using Microsoft.Ceres.SearchCore.TenantMapping.Move;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.TenantMapping.TenantMove;

internal class ContentApiTenantIndexDeleter : ITenantIndexDeleter
{
	[Serializable]
	public class InvalidCallbackException : Exception
	{
		internal InvalidCallbackException(string msg)
			: base(msg)
		{
		}

		protected InvalidCallbackException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	private class CallbackWrapper
	{
		public int DocumentId { get; set; }

		public Guid TenantId { get; set; }

		public SearchIndexSystemInfo IndexSystem { get; set; }

		public IndexDeleterCallback Callback { get; set; }

		public void Invoke(bool success)
		{
			if (success)
			{
				ULS.SendTraceTag(4211025u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Concat("Tenant partioning: Successfully deleted ", TenantId, " from index system ", IndexSystem));
			}
			else
			{
				ULS.SendTraceTag(4211026u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Concat("Tenant partioning: Failed to delete ", TenantId, " from index system ", IndexSystem));
			}
			Callback.Invoke(TenantId, IndexSystem, success);
		}
	}

	private readonly List<CallbackWrapper> callbacks = new List<CallbackWrapper>();

	private readonly IDocumentFeeder feeder;

	public ContentApiTenantIndexDeleter(IDocumentFeeder feeder)
	{
		feeder.SetCallbackHandlers(Completed, Failed);
		this.feeder = feeder;
	}

	public void DeleteTenantFromIndex(Guid tenantId, SearchIndexSystemInfo indexSystem, IndexDeleterCallback callback)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(4211027u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Tenant partitioning: Deleting tenant {0} from index system {1}", tenantId, indexSystem);
		int count = callbacks.Count;
		Document val = new Document(string.Concat(count), Operation.DeleteSelection);
		val.SetString("indexSystem", indexSystem.IndexSystemName);
		val.SetGuid("tenantId", tenantId);
		callbacks.Add(new CallbackWrapper
		{
			DocumentId = count,
			Callback = callback,
			IndexSystem = indexSystem,
			TenantId = tenantId
		});
		feeder.Submit(val);
	}

	private CallbackWrapper GetCallback(string documentId)
	{
		int num = int.Parse(documentId, CultureInfo.InvariantCulture);
		if (callbacks.Count < num)
		{
			throw new InvalidCallbackException("Document Id was not used to send a message " + documentId);
		}
		if (callbacks[num].DocumentId != num)
		{
			throw new InvalidCallbackException("Document Id at index " + documentId + " was incorrect. This looks like a bug.");
		}
		return callbacks[num];
	}

	private void Completed(object val, DocumentCallback callback)
	{
		CallbackWrapper callback2 = GetCallback(callback.DocumentID);
		ULS.SendTraceTag(4211028u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Tenant partitioning: Deleted tenant {0} from index system {1}", callback2.TenantId, callback2.IndexSystem.Ordinal);
		callback2.Invoke(success: true);
	}

	private static string ListToString(IEnumerable<object> lst)
	{
		if (lst == null)
		{
			return string.Empty;
		}
		return lst.Aggregate("{ ", (string current, object item) => current + ", " + item) + " }";
	}

	private void Failed(object val, DocumentCallback callback)
	{
		CallbackWrapper callback2 = GetCallback(callback.DocumentID);
		ULS.SendTraceTag(4211029u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Tenant partioning: Delete failure when deleting tenant {0} from index system {1}: {2}", callback2.TenantId, callback2.IndexSystem, ListToString(callback.Messages));
		callback2.Invoke(success: false);
	}
}
