using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ParameterCollection : IEnumerable<Parameter>, IEnumerable
{
	private Method method;

	private IList<Parameter> parameters = new List<Parameter>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal ParameterCollection(Method method, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
		this.method = method;
		if (this.method == null)
		{
			throw new ArgumentNullException("method");
		}
	}

	public IEnumerator<Parameter> GetEnumerator()
	{
		EnsureParameters();
		return parameters.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Parameter>)this).GetEnumerator();
	}

	public Parameter Create(string name, bool isCached, DirectionType direction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Parameter.Create(name, isCached, direction, method, metadataCatalog);
	}

	private void EnsureParameters()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		parameters.Clear();
		ParameterStruct[] parametersForMethod = metadataCatalog.ServiceApplicationProxy.GetParametersForMethod(method.Id, metadataCatalog.PartitionId);
		ParameterStruct[] array = parametersForMethod;
		foreach (ParameterStruct parameterStruct in array)
		{
			parameters.Add(new Parameter(parameterStruct.Id, parameterStruct.Name, parameterStruct.IsCached, parameterStruct.ObjectVersion, parameterStruct.MethodId, parameterStruct.OrdinalNumber, parameterStruct.Direction, metadataCatalog));
		}
	}
}
