namespace Microsoft.Office.Project.Server.Diagnostics;

internal sealed class POID : POIDBase
{
	private static POID _MspsqsQueueGeneral_Obj;

	private static POID _MspsqsJobsInstance_Obj;

	private static POID _MspsqsQueueService_Obj;

	public static POID MspsqsQueueGeneral_Obj
	{
		get
		{
			if (_MspsqsQueueGeneral_Obj == null)
			{
				_MspsqsQueueGeneral_Obj = new POID(516875576u);
			}
			return _MspsqsQueueGeneral_Obj;
		}
	}

	public static POID MspsqsJobsInstance_Obj
	{
		get
		{
			if (_MspsqsJobsInstance_Obj == null)
			{
				_MspsqsJobsInstance_Obj = new POID(1137489871u);
			}
			return _MspsqsJobsInstance_Obj;
		}
	}

	public static POID MspsqsQueueService_Obj
	{
		get
		{
			if (_MspsqsQueueService_Obj == null)
			{
				_MspsqsQueueService_Obj = new POID(1546846410u);
			}
			return _MspsqsQueueService_Obj;
		}
	}

	private POID(uint value)
		: base(value)
	{
	}
}
