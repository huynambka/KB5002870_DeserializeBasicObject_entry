using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class TimerMessage
{
	private DateTime _createdDate;

	private bool _fail;

	private bool _doGroupRetry;

	private bool _abort;

	private bool _succeed;

	private bool _block;

	private bool _skipIfDuplicate = true;

	private int _processTime;

	private TimeSpan _wakeupTime = TimeSpan.Zero;

	private int _sleepIterations;

	public DateTime CreatedDate => _createdDate;

	public TimeSpan Age => DateTime.UtcNow - _createdDate;

	public bool Fail
	{
		get
		{
			return _fail;
		}
		set
		{
			_fail = value;
		}
	}

	public bool DoGroupRetry
	{
		get
		{
			return _doGroupRetry;
		}
		set
		{
			_doGroupRetry = value;
		}
	}

	public bool Abort
	{
		get
		{
			return _abort;
		}
		set
		{
			_abort = value;
		}
	}

	public bool Succeed
	{
		get
		{
			return _succeed;
		}
		set
		{
			_succeed = value;
		}
	}

	public bool Block
	{
		get
		{
			return _block;
		}
		set
		{
			_block = value;
		}
	}

	public bool SkipIfDuplicate
	{
		get
		{
			return _skipIfDuplicate;
		}
		set
		{
			_skipIfDuplicate = value;
		}
	}

	public int ProcessTime
	{
		get
		{
			return _processTime;
		}
		set
		{
			_processTime = value;
		}
	}

	public TimeSpan WakeupTime
	{
		get
		{
			return _wakeupTime;
		}
		set
		{
			_wakeupTime = value;
		}
	}

	public int SleepIterations
	{
		get
		{
			return _sleepIterations;
		}
		set
		{
			_sleepIterations = value;
		}
	}

	public TimerMessage()
	{
		_createdDate = DateTime.UtcNow;
	}
}
