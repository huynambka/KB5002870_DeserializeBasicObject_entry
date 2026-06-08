using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IViewFieldCache<T> where T : IViewField
{
	T this[Guid fieldUid] { get; }

	T this[PWAViewType pwaViewTypes, Guid fieldUid] { get; }

	IEnumerable<T> GetAllFieldsForViewType(PWAViewType viewType);

	bool IsFieldUidInView(PWAViewType pWAViewType, Guid fieldUid);

	IEnumerable<T> GetFieldsWithSqlName(string fieldNameSql);
}
