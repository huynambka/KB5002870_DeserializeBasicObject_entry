using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal class QueryTerm
{
	internal class SearchPid
	{
		private string _strName;

		public SearchPid(string strName)
		{
			_strName = strName;
		}

		public bool MatchPid(Pid target)
		{
			return target.Name == _strName;
		}
	}

	private string _strTerm;

	private float _Score;

	private float _tfw;

	private int _n;

	private int _N;

	private float _RW;

	private List<Pid> _PropHits;

	public string TermName => _strTerm;

	public float Score => _Score;

	public float TFW
	{
		get
		{
			return _tfw;
		}
		set
		{
			_tfw = value;
		}
	}

	public int n => _n;

	public int N => _N;

	public float RW => _RW;

	public List<Pid> Pids => _PropHits;

	public QueryTerm(string strTerm, float Score, int n, int N, float RW)
	{
		_strTerm = strTerm;
		_Score = Score;
		_n = n;
		_N = N;
		_RW = RW;
		_PropHits = new List<Pid>();
	}

	public void AddPid(Pid pid)
	{
		_PropHits.Add(pid);
	}

	public Pid FindPid(string strName)
	{
		SearchPid searchPid = new SearchPid(strName);
		return _PropHits.Find(searchPid.MatchPid);
	}
}
