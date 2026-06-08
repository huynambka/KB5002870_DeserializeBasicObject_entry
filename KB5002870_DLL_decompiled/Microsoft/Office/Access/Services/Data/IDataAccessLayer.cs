using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.Office.Access.Services.Data;

internal interface IDataAccessLayer
{
	CultureInfo DataLocale { get; }

	CultureInfo CollationLocale { get; }

	DataTable GetData(Guid listID, IEnumerable<string> fields, string restriction);

	int Update(string listName, IDictionary keys, IDictionary values, IDictionary oldValues);

	int Insert(string listName, IDictionary values, out int newKey);

	int Delete(string listName, IDictionary keys);
}
