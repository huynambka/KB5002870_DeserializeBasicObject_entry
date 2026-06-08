using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal abstract class ExpressionBaseCompatibleRec<TResultType> : IExpression<TResultType>
{
	internal sealed class InOutMapRec
	{
		internal int InPos;

		internal int InSubPos;

		internal int OutPos;

		internal InOutMapRec(int inPos, int inSubPos, int outPos)
		{
			InPos = inPos;
			InSubPos = inSubPos;
			OutPos = outPos;
		}
	}

	private const string logprefix = "ExpressionBaseCompatibleRec: ";

	private IRecordTypeDescriptor _compatibleDescr;

	private IRecordImplDescriptor _compatibleDescrImpl;

	private IUpdateableRecord _compatibleRec;

	private List<InOutMapRec> _inoutFieldMap;

	private bool _isMaster;

	public IUpdateableRecord CompatibleRec => _compatibleRec;

	public IRecordTypeDescriptor CompatibleRecDescr
	{
		get
		{
			return _compatibleDescr;
		}
		protected set
		{
			_compatibleDescr = value;
			_compatibleDescrImpl = RecordImplDescriptors.StandardImplementation(_compatibleDescr);
		}
	}

	protected void CreateCompatibleRecord()
	{
		if (_compatibleDescrImpl != null)
		{
			_compatibleRec = _compatibleDescrImpl.CreateUpdatableRecord();
		}
	}

	protected abstract TResultType Execute();

	protected abstract IExpression<TResultType> CreateWorkerImpl();

	protected ExpressionBaseCompatibleRec()
	{
		_compatibleDescr = null;
		_compatibleDescrImpl = null;
		_compatibleRec = null;
		_inoutFieldMap = null;
		_isMaster = true;
	}

	protected ExpressionBaseCompatibleRec(ExpressionBaseCompatibleRec<TResultType> master)
	{
		_compatibleDescr = master._compatibleDescr;
		_compatibleDescrImpl = master._compatibleDescrImpl;
		_compatibleRec = null;
		_inoutFieldMap = null;
		_isMaster = false;
	}

	public IExpression<TResultType> CreateWorker()
	{
		return CreateWorkerImpl();
	}

	public TResultType Execute(IRecord data)
	{
		if (!PrepareExecution(data))
		{
			return default(TResultType);
		}
		return Execute();
	}

	protected bool PrepareExecution(IRecord data)
	{
		if (_isMaster)
		{
			throw new InvalidOperationException("Execute must be called on worker instances only.");
		}
		if (_inoutFieldMap == null && !CreateMap(data, out var errormsg))
		{
			ULS.SendTraceTag(2479748u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExpressionBaseCompatibleRec: CreateMap() failed with error: " + errormsg);
			return false;
		}
		PopulateCompatibleRec(data);
		return true;
	}

	protected bool PrepareExecution(IReadOnlyPropertyCollection properties)
	{
		if (_isMaster)
		{
			throw new InvalidOperationException("Execute must be called on worker instances only.");
		}
		CreateCompatibleRecord();
		PopulateCompatibleRec(properties);
		return true;
	}

	protected bool PrepareExecution(DataRow row)
	{
		if (_isMaster)
		{
			throw new InvalidOperationException("Execute must be called on worker instances only.");
		}
		CreateCompatibleRecord();
		PopulateCompatibleRec(row);
		return true;
	}

	protected bool CreateMap(IRecord rec, out string errormsg)
	{
		IRecordTypeDescriptor type = rec.Descriptor.Type;
		if (_compatibleDescr == null)
		{
			errormsg = "CompatibleRecDescr was not assigned";
			return false;
		}
		errormsg = "";
		_compatibleRec = _compatibleDescrImpl.CreateUpdatableRecord();
		_inoutFieldMap = new List<InOutMapRec>();
		for (int i = 0; i < _compatibleDescr.Count; i++)
		{
			string name = _compatibleDescr[i].Name;
			bool flag = false;
			if (type.Contains(name))
			{
				int inPos = type.Position(name);
				_inoutFieldMap.Add(new InOutMapRec(inPos, -1, i));
				flag = true;
			}
			else
			{
				for (int j = 0; j < ((IFieldTuple)rec).Count; j++)
				{
					IField obj = ((IFieldTuple)rec)[j];
					IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
					if (val == null)
					{
						continue;
					}
					for (int k = 0; k < val.FieldCount; k++)
					{
						if (string.Compare(val.Name(k), name, ignoreCase: true) == 0)
						{
							_inoutFieldMap.Add(new InOutMapRec(j, k, i));
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			if (flag)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2479749u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExpressionBaseCompatibleRec: Field {0} mapped", name);
				}
				continue;
			}
			_inoutFieldMap.Add(new InOutMapRec(-1, -1, i));
			string text = $"Field {name} not found in the data record. ";
			errormsg += text;
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2479750u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExpressionBaseCompatibleRec: " + text);
			}
		}
		return true;
	}

	private void PopulateCompatibleRec(IRecord data)
	{
		string text = "";
		foreach (InOutMapRec item in _inoutFieldMap)
		{
			try
			{
				if (item.InSubPos < 0)
				{
					if (item.InPos < 0)
					{
						text = ((IRecord)_compatibleRec).Descriptor.Type[item.OutPos].Name;
						if (_compatibleRec[item.OutPos].Value != null)
						{
							_compatibleRec[item.OutPos].Value = GetDefaultValue(_compatibleRec[item.OutPos].Value.GetType());
						}
					}
					else
					{
						text = data.Descriptor.Type[item.InPos].Name;
						if (((IFieldTuple)data)[item.InPos].Value != null)
						{
							_compatibleRec[item.OutPos].Value = ((IFieldTuple)data)[item.InPos].Value;
						}
						else if (_compatibleRec[item.OutPos].Value != null)
						{
							_compatibleRec[item.OutPos].Value = GetDefaultValue(_compatibleRec[item.OutPos].Value.GetType());
						}
					}
				}
				else
				{
					IField obj = ((IFieldTuple)data)[item.InPos];
					IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
					text = val.Name(item.InSubPos);
					if (val[item.InSubPos].Value != null)
					{
						_compatibleRec[item.OutPos].Value = val[item.InSubPos].Value;
					}
					else if (_compatibleRec[item.OutPos].Value != null)
					{
						_compatibleRec[item.OutPos].Value = GetDefaultValue(_compatibleRec[item.OutPos].Value.GetType());
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2479751u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExpressionBaseCompatibleRec: Attempt to assign value to field {0} caused exception {1}", text, ex.ToString());
				Type type = ((object)((IRecord)_compatibleRec).Descriptor.Type[item.OutPos]).GetType();
				if (type.IsValueType)
				{
					object obj2 = Activator.CreateInstance(type);
					ULS.SendTraceTag(8704011u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExpressionBaseCompatibleRec: Attempting to assign value {0} to field {1}", obj2, text);
					_compatibleRec[item.OutPos].Value = obj2;
				}
				else if (_compatibleRec[item.OutPos] is IUpdateableBooleanField)
				{
					ULS.SendTraceTag(8704012u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExpressionBaseCompatibleRec: Assigning value false to boolean field {0}", text);
					_compatibleRec[item.OutPos].Value = false;
				}
				else
				{
					try
					{
						ULS.SendTraceTag(8704013u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExpressionBaseCompatibleRec: Assigning null value to field {0}", text);
						_compatibleRec[item.OutPos].Value = null;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(8704014u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExpressionBaseCompatibleRec: Attempt to assign null value to field {0} caused exception {1}", text, ex2.ToString());
					}
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2479752u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExpressionBaseCompatibleRec: Field {0} populated with value {1}", text, (_compatibleRec[item.OutPos].Value == null) ? "null" : _compatibleRec[item.OutPos].Value.ToString());
			}
		}
	}

	private static object GetDefaultValue(Type t)
	{
		if (t.IsValueType)
		{
			return Activator.CreateInstance(t);
		}
		return null;
	}

	private void PopulateCompatibleRec(IReadOnlyPropertyCollection properties)
	{
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)CompatibleRecDescr)
		{
			try
			{
				object value = null;
				properties.TryGetValue(item.Name, out value);
				if (value != null)
				{
					CompatibleRec[item.Position].Value = value;
				}
				else
				{
					CompatibleRec[item.Position].Value = GetDefault(((IRecord)CompatibleRec).Descriptor[item.Position]);
				}
			}
			catch (Exception ex)
			{
				CompatibleRec[item.Position].Value = GetDefault(((IRecord)CompatibleRec).Descriptor[item.Position]);
				ULS.SendTraceTag(2479753u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExpressionBaseCompatibleRec: Attempt to assign value to field caused exception {0}", Logs.ExceptionInfo(ex));
			}
		}
	}

	private void PopulateCompatibleRec(DataRow row)
	{
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)CompatibleRecDescr)
		{
			try
			{
				object obj = null;
				if (row.Table.Columns.Contains(item.Name) && !row.IsNull(item.Name))
				{
					obj = row[item.Name];
				}
				if (obj != null)
				{
					CompatibleRec[item.Position].Value = obj;
				}
				else
				{
					CompatibleRec[item.Position].Value = GetDefault(((IRecord)CompatibleRec).Descriptor[item.Position]);
				}
			}
			catch (Exception ex)
			{
				CompatibleRec[item.Position].Value = GetDefault(((IRecord)CompatibleRec).Descriptor[item.Position]);
				ULS.SendTraceTag(2479754u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExpressionBaseCompatibleRec: Attempt to assign value to field caused exception {0}", Logs.ExceptionInfo(ex));
			}
		}
	}

	private static object GetDefault(IFieldImplDescriptor descriptor)
	{
		if (descriptor.IsPrimitiveImplementation() && descriptor.Type != null)
		{
			return Activator.CreateInstance(descriptor.Type.PrimitiveValueType);
		}
		if (descriptor.Type != null && descriptor.Type.ValueType.IsValueType)
		{
			return Activator.CreateInstance(descriptor.Type.ValueType);
		}
		return null;
	}
}
