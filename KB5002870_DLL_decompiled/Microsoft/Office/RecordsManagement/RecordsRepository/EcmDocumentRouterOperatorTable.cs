using System.Collections;
using System.Reflection;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterOperatorTable
{
	private Hashtable methodHash;

	internal MethodInfo this[string operatorName]
	{
		get
		{
			return methodHash[operatorName] as MethodInfo;
		}
		set
		{
			methodHash[operatorName] = value;
		}
	}

	private EcmDocumentRouterOperatorTable()
	{
	}

	internal EcmDocumentRouterOperatorTable(MethodInfo[] methods)
	{
		methodHash = new Hashtable();
		foreach (MethodInfo methodInfo in methods)
		{
			methodHash.Add(methodInfo.Name, methodInfo);
		}
	}
}
