using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class EpochManager
{
	protected double mInitRate;

	protected double mRate;

	protected Random mRandom;

	protected bool mRestart;

	protected RunParameters mRunParams;

	protected int mEpochNum;

	protected double mLastPerf;

	protected double mBestPerf;

	protected int mBestEpoch;

	protected double mBestPerfThisRestart;

	protected int mBestEpochThisRestart;

	protected int mMinRestartPeriod;

	protected int mMaxNumEpochs;

	private int mNumRateDrops;

	protected double mRateReductionFlip;

	internal bool Restart => mRestart;

	internal int EpochNum
	{
		get
		{
			return mEpochNum;
		}
		set
		{
			mEpochNum = value;
		}
	}

	internal double Rate => mRate;

	internal EpochManager(RunParameters rps)
	{
		mInitRate = (mRate = rps.InitLearningRate);
		mRandom = new Random(rps.Seed);
		mMinRestartPeriod = rps.MinRestartPeriod;
		mMaxNumEpochs = rps.NumEpochs;
		mEpochNum = 0;
		mRunParams = rps;
		mRateReductionFlip = rps.RateReductionFlip;
		mBestPerf = double.MinValue;
		Reset();
	}

	protected void Reset()
	{
		mNumRateDrops = 0;
		mBestPerfThisRestart = double.MinValue;
		mBestEpochThisRestart = mEpochNum + 1;
		mRate = mInitRate;
		mLastPerf = double.MinValue;
	}

	protected void LogBestEpochs(double epochScore)
	{
		double num = 1.0;
		if (num * epochScore > num * mBestPerf)
		{
			mBestPerf = epochScore;
			mBestEpoch = mEpochNum;
		}
		if (num * epochScore > num * mBestPerfThisRestart)
		{
			mBestPerfThisRestart = epochScore;
			mBestEpochThisRestart = mEpochNum;
		}
	}

	internal double UpdateLearningRate(double epochScore)
	{
		LogBestEpochs(epochScore);
		mRestart = false;
		if (mBestEpochThisRestart < mEpochNum)
		{
			if (mEpochNum - mBestEpochThisRestart >= mMinRestartPeriod)
			{
				Reset();
				mRestart = true;
			}
			else if (mRandom.NextDouble() < mRateReductionFlip)
			{
				mRate = mInitRate * Math.Pow(0.8, mNumRateDrops++);
			}
		}
		return mRate;
	}

	internal bool MoveNext()
	{
		mEpochNum++;
		return mEpochNum <= mMaxNumEpochs;
	}

	internal string EpochNumString()
	{
		return string.Format("{0}{1}\t{2}", (mEpochNum == mBestEpoch) ? "*" : " ", (mEpochNum == mBestEpochThisRestart) ? "#" : " ", mEpochNum);
	}
}
