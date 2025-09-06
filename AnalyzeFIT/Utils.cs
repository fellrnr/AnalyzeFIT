using System;
using System.Collections.Generic;
using System.Linq;
using ZedGraph;
using System.Text;
using System.Threading.Tasks;

namespace AnalyzeFIT
{
    class Utils
    {

        public static string OptimizeLinearRegression(List<double?> xList, List<double?> yList, int limit)
        {
            double rsquared;
            double yintercept;
            double slope;
            double?[] xVals = xList.ToArray();
            double?[] yVals = yList.ToArray();

            double bestrsquared = 0;
            double bestyintercept = 0;
            double bestslope = 0;
            int besti = 0;

            string Relationships = "";

            for (int i = 0; i < limit; i++)
            {
                Utils.OffsetLinearRegression(xVals, yVals, i, out rsquared, out yintercept, out slope);
                Relationships += string.Format("Power to Heart Rate, offset {3:00}, rsquared {0:0.000}, yintercept {1:000.000}, slope {2:000.000}\n", rsquared, yintercept, slope, i);
                if (rsquared > bestrsquared)
                {
                    bestrsquared = rsquared;
                    bestslope = slope;
                    bestyintercept = yintercept;
                    besti = i;
                }
            }
            Relationships += string.Format("Power to Heart Rate, offset {3:00}, rsquared {0:0.000}, yintercept {1:000.000}, slope {2:000.000} (best)", bestrsquared, bestyintercept, bestslope, besti);

            return Relationships;
        }

        public static Dictionary<DateTime, double?> PopulatePerSecond(List<double?> values, List<System.DateTime> TimeStamps, List<double?> OutputJustValues)
        {
            SortedDictionary<DateTime, double> input = Convert(values, TimeStamps);
            List<DateTime> keys = input.Keys.ToList();
            Dictionary<DateTime, double?> retval = new Dictionary<DateTime, double?>();

            for (DateTime target = TimeStamps.First(); target <= TimeStamps.Last(); target = target.AddSeconds(1))
            {
                double? value = interpolate(input, keys, target);

                retval.Add(target, value);
                OutputJustValues.Add(value);
            }

            return retval;
        }

        private static double? interpolate(SortedDictionary<DateTime, double> dict, List<DateTime> keys, DateTime target)
        {
        
            int index = keys.BinarySearch(target);
            if(index >= 0)
            {
                return dict[target];
            }
            if (index == keys.Count || index == 0)
                return null;

            int nextindex = ~index;
            int previndex = nextindex - 1;
            if (nextindex == keys.Count)
                return null;

            long x = target.Ticks;
            long x0 = keys[previndex].Ticks;
            long x1 = keys[nextindex].Ticks;
            double y0 = dict[keys[previndex]];
            double y1 = dict[keys[nextindex]];

            return y0 + (x - x0) * (y1 - y0) / (x1 - x0);
        }


        private static int FindFirst(List<double?> values)
        {
            for(int i=0; i < values.Count; i++)
            {
                if (values[i] != null)
                    return i;
            }
            return -1;
        }

        public static SortedDictionary<DateTime, double> Convert(List<double?> values, List<System.DateTime> TimeStamps)
        {
            SortedDictionary<DateTime, double> retval = new SortedDictionary<DateTime, double>();

            for (int i = 0; i < values.Count; i++)
            {
                if (values[i] != null)
                    retval.Add(TimeStamps[i], (double)values[i]);
            }


            return retval;
        }


        public static List<double?> MinuteAverages(List<double?> persec, List<System.DateTime> TimeStamps)
        {
            List<double?> output = new List<double?>();

            Dictionary<DateTime, double> sums= new Dictionary<DateTime, double>();
            Dictionary<DateTime, int> counts = new Dictionary<DateTime, int>();
            //foreach (DateTime dt in TimeStamps)
            for(int i=0; i < TimeStamps.Count && i < persec.Count; i++) //there might not be all the values
            {
                DateTime dt = TimeStamps[i];
                DateTime tothemin = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);
                if (!sums.ContainsKey(tothemin))
                {
                    sums.Add(tothemin, 0);
                    counts.Add(tothemin, 0);
                }
                if (persec[i] != null)
                {
                    sums[tothemin] += (double)persec[i];
                    counts[tothemin]++;
                }
            }

            foreach (DateTime dt in TimeStamps)
            {
                DateTime tothemin = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);
                if (!sums.ContainsKey(tothemin))
                {
                    output.Add(null);
                }
                else
                {
                    double avg = sums[tothemin] / counts[tothemin];
                    output.Add(avg);
                }
            }

            return output;
        }

        public static string TRIMPv(List<double?> persec, List<double?> WBalance, List<System.DateTime> TimeStamps, double PowerAtVO2max)
        {
            double CumulativeTRIMPw = 0;
            double CumulativeTRIMPwX = 0;
            double CumulativeTRIMPv = 0;
            double WPRIME = 20000;
            DateTime? previous = null;
            for (int i = 0; i < TimeStamps.Count && i < persec.Count; i++)
            {
                DateTime dt = TimeStamps[i];
                if (previous != null)
                {
                    TimeSpan ts = dt - (DateTime)previous;
                    double thistime = ts.TotalSeconds;


                    double wbal = (double)WBalance[i];
                    double wdiff = WPRIME - wbal;
                    double thisTRIMPw = wdiff * thistime / 1000.0;
                    CumulativeTRIMPw += thisTRIMPw;


                    if(persec[i] != null && ((double)persec[i]) > PowerAtVO2max)
                    {
                        double power = (double)persec[i];
                        double powerratio = power / PowerAtVO2max;
                        double level = powerratio * powerratio * powerratio;
                        double thisTRIMPv = level * thistime;
                        CumulativeTRIMPv += thisTRIMPv;
                        CumulativeTRIMPwX += thisTRIMPw;
                    }
                }
                previous = dt;
            }

            string retval = String.Format("TRIMPw {0:0.0}, TRIMPwX {1:0.0}, TRIMPv {2:0.0}", CumulativeTRIMPw, CumulativeTRIMPwX, CumulativeTRIMPv);
            return retval;
        }


        public static List<double?> SimpleSlope(List<double?> elevation, List<double?> distance)
        {
            List<double?> output = new List<double?>();

            double? prevEle = null;
            double? prevDist = null;

            for (int i = 0; i < elevation.Count(); i++)
            {
                double? result = null;
                if (distance[i] != null && elevation[i] != null)
                {
                    if (prevEle != null && prevDist != null)
                    {
                        double deltaDist = distance[i].Value - prevDist.Value;
                        double deltaEle = elevation[i].Value - prevEle.Value;
                        if (deltaDist > 1.0) //if we've not moved one meter, ignore
                        {
                            result = deltaEle / deltaDist;

                            if (result > 0.5)
                                result = 0.5;
                            if (result < -0.5)
                                result = -0.5;
                        }
                    }
                    prevEle = elevation[i];
                    prevDist = distance[i];
                }
                output.Add(result);
            }
            return output;
        }

        public static List<double?> Slope(List<double?> elevation, List<double?> distance, List<System.DateTime> TimeStamps, System.DateTime StartTime)
        {
            List<double?> output = new List<double?>();
            double?[] xVals = elevation.ToArray();
            double?[] yVals = distance.ToArray();

            const int window = 10; //meters
            const int mincount = 5;
            for (int i = 0; i < elevation.Count(); i++)
            {
                double? result = null;
                if (distance[i] != null && elevation[i] != null)
                {
                    double end = (double)distance[i];
                    //i is the end, find the start
                    int found = -1;
                    for (int j = i; j > 0 && found < 0; j--)
                    {
                        //DateTime test = TimeStamps[j];
                        //TimeSpan span = end - test;
                        double? test = distance[j];
                        if (test != null && (end - test) > window && j < i-mincount)
                        {
                            found = j;
                        }
                    }

                    if (found > 0)
                    {
                        double rsquared;
                        double yintercept;
                        double slope;

                        LinearRegression(xVals, yVals, found, i, out rsquared, out yintercept, out slope);
                        if (!double.IsNaN(slope) && !double.IsInfinity(slope))
                        {
                            if(slope > 100 || slope < -100)
                            {
                                string s = "";
                                for(int k=found; k < i; k++)
                                {
                                    s += string.Format("{0:0.##} {1:0.##},", xVals[k], yVals[k]);
                                }
                                
                            }
                            result = slope;
                        }
                    }
                }
                output.Add(result);
            }


            return output;
        }


        public static List<double?> Slope2(List<double?> data)
        {
            List<double?> output = new List<double?>();

            Queue<double> queue = new Queue<double>();

            foreach (double? x in data)
            {
                if (x != null)
                {
                    queue.Enqueue((double)x);
                    const int window = 30;
                    while (queue.Count > window)
                    {
                        queue.Dequeue();
                    }
                    double rsquared;
                    double yintercept;
                    double slope;
                    double[] vals = queue.ToArray();
                    LinearRegression(vals, out rsquared, out yintercept, out slope);
                    if (!double.IsNaN(slope))
                        output.Add(slope);
                    else
                        output.Add(null);
                }
                else
                {
                    output.Add(null);
                }
            }


            return output;
        }

        public static void LinearRegression(double?[] xVals, double?[] yVals,
             out double rsquared, out double yintercept,
             out double slope)
        {
            LinearRegression(xVals, yVals, 0, xVals.Length, out rsquared, out yintercept, out slope);
        }

        public static void LinearRegression(double?[] xVals, double?[] yVals,
                    int inclusiveStart, int exclusiveEnd,
                    out double rsquared, out double yintercept,
                    out double slope)
        {
            //Debug.Assert(xVals.Length == yVals.Length);
            double sumOfX = 0;
            double sumOfY = 0;
            double sumOfXSq = 0;
            double sumOfYSq = 0;
            double ssX = 0;
            double ssY = 0;
            double sumCodeviates = 0;
            double sCo = 0;
            double count = 0;
            for (int ctr = inclusiveStart; ctr < exclusiveEnd; ctr++)
            {
                if (xVals[ctr] != null && yVals[ctr] != null)
                {
                    double x = (double)xVals[ctr];
                    double y = (double)yVals[ctr];
                    sumCodeviates += x * y;
                    sumOfX += x;
                    sumOfY += y;
                    sumOfXSq += x * x;
                    sumOfYSq += y * y;
                    count++;
                }
            }
            ssX = sumOfXSq - ((sumOfX * sumOfX) / count);
            ssY = sumOfYSq - ((sumOfY * sumOfY) / count);
            double RNumerator = (count * sumCodeviates) - (sumOfX * sumOfY);
            double RDenom = (count * sumOfXSq - (sumOfX * sumOfX))
             * (count * sumOfYSq - (sumOfY * sumOfY));
            sCo = sumCodeviates - ((sumOfX * sumOfY) / count);

            double meanX = sumOfX / count;
            double meanY = sumOfY / count;
            double dblR = RNumerator / Math.Sqrt(RDenom);
            rsquared = dblR * dblR;
            yintercept = meanY - ((sCo / ssX) * meanX);
            slope = sCo / ssX;
        }

        public static void OffsetLinearRegression(double?[] xVals, double?[] yVals,
                    int yOffset,
                    out double rsquared, out double yintercept,
                    out double slope)
        {
            //Debug.Assert(xVals.Length == yVals.Length);
            double sumOfX = 0;
            double sumOfY = 0;
            double sumOfXSq = 0;
            double sumOfYSq = 0;
            double ssX = 0;
            double ssY = 0;
            double sumCodeviates = 0;
            double sCo = 0;
            double count = 0;
            for (int ctr = 0; ctr < yVals.Length; ctr++)
            {
                int yposition = ctr + yOffset;
                if (xVals[ctr] != null && yposition >= 0 && yposition < yVals.Length && yVals[yposition] != null)
                {
                    double x = (double)xVals[ctr];
                    double y = (double)yVals[yposition];
                    sumCodeviates += x * y;
                    sumOfX += x;
                    sumOfY += y;
                    sumOfXSq += x * x;
                    sumOfYSq += y * y;
                    count++;
                }
            }
            ssX = sumOfXSq - ((sumOfX * sumOfX) / count);
            ssY = sumOfYSq - ((sumOfY * sumOfY) / count);
            double RNumerator = (count * sumCodeviates) - (sumOfX * sumOfY);
            double RDenom = (count * sumOfXSq - (sumOfX * sumOfX))
             * (count * sumOfYSq - (sumOfY * sumOfY));
            sCo = sumCodeviates - ((sumOfX * sumOfY) / count);

            double meanX = sumOfX / count;
            double meanY = sumOfY / count;
            double dblR = RNumerator / Math.Sqrt(RDenom);
            rsquared = dblR * dblR;
            yintercept = meanY - ((sCo / ssX) * meanX);
            slope = sCo / ssX;
        }


        public static void LinearRegression(PointPairList theXYValuePairs,
                             out double rsquared, out double yintercept,
                             out double slope)
        {
            //Debug.Assert(xVals.Length == yVals.Length);
            double sumOfX = 0;
            double sumOfY = 0;
            double sumOfXSq = 0;
            double sumOfYSq = 0;
            double ssX = 0;
            double ssY = 0;
            double sumCodeviates = 0;
            double sCo = 0;
            double count = theXYValuePairs.Count();
            foreach (PointPair pair in theXYValuePairs)
            {
                double x = pair.X;
                double y = pair.Y;
                sumCodeviates += x * y;
                sumOfX += x;
                sumOfY += y;
                sumOfXSq += x * x;
                sumOfYSq += y * y;
            }
            ssX = sumOfXSq - ((sumOfX * sumOfX) / count);
            ssY = sumOfYSq - ((sumOfY * sumOfY) / count);
            double RNumerator = (count * sumCodeviates) - (sumOfX * sumOfY);
            double RDenom = (count * sumOfXSq - (sumOfX * sumOfX))
             * (count * sumOfYSq - (sumOfY * sumOfY));
            sCo = sumCodeviates - ((sumOfX * sumOfY) / count);

            double meanX = sumOfX / count;
            double meanY = sumOfY / count;
            double dblR = RNumerator / Math.Sqrt(RDenom);
            rsquared = dblR * dblR;
            yintercept = meanY - ((sCo / ssX) * meanX);
            slope = sCo / ssX;
        }


        public static void LinearRegression(double[] xVals, 
                                     out double rsquared, out double yintercept,
                                     out double slope)
        {
            //Debug.Assert(xVals.Length == yVals.Length);
            double sumOfX = 0;
            double sumOfY = 0;
            double sumOfXSq = 0;
            double sumOfYSq = 0;
            double ssX = 0;
            double ssY = 0;
            double sumCodeviates = 0;
            double sCo = 0;
            double count = xVals.Count();

            for (int ctr = 0; ctr < xVals.Count(); ctr++)
            {
                double x = xVals[ctr];
                double y = ctr;
                sumCodeviates += x * y;
                sumOfX += x;
                sumOfY += y;
                sumOfXSq += x * x;
                sumOfYSq += y * y;
            }
            ssX = sumOfXSq - ((sumOfX * sumOfX) / count);
            ssY = sumOfYSq - ((sumOfY * sumOfY) / count);
            double RNumerator = (count * sumCodeviates) - (sumOfX * sumOfY);
            double RDenom = (count * sumOfXSq - (sumOfX * sumOfX))
             * (count * sumOfYSq - (sumOfY * sumOfY));
            sCo = sumCodeviates - ((sumOfX * sumOfY) / count);

            double meanX = sumOfX / count;
            double meanY = sumOfY / count;
            double dblR = RNumerator / Math.Sqrt(RDenom);
            rsquared = dblR * dblR;
            yintercept = meanY - ((sCo / ssX) * meanX);
            slope = sCo / ssX;
        }

        public static void LinearRegression(double[] xVals, double[] yVals,
                                     int inclusiveStart, int exclusiveEnd,
                                     out double rsquared, out double yintercept,
                                     out double slope)
        {
            //Debug.Assert(xVals.Length == yVals.Length);
            double sumOfX = 0;
            double sumOfY = 0;
            double sumOfXSq = 0;
            double sumOfYSq = 0;
            double ssX = 0;
            double ssY = 0;
            double sumCodeviates = 0;
            double sCo = 0;
            double count = exclusiveEnd - inclusiveStart;

            for (int ctr = inclusiveStart; ctr < exclusiveEnd; ctr++)
            {
                double x = xVals[ctr];
                double y = yVals[ctr];
                sumCodeviates += x * y;
                sumOfX += x;
                sumOfY += y;
                sumOfXSq += x * x;
                sumOfYSq += y * y;
            }
            ssX = sumOfXSq - ((sumOfX * sumOfX) / count);
            ssY = sumOfYSq - ((sumOfY * sumOfY) / count);
            double RNumerator = (count * sumCodeviates) - (sumOfX * sumOfY);
            double RDenom = (count * sumOfXSq - (sumOfX * sumOfX))
             * (count * sumOfYSq - (sumOfY * sumOfY));
            sCo = sumCodeviates - ((sumOfX * sumOfY) / count);

            double meanX = sumOfX / count;
            double meanY = sumOfY / count;
            double dblR = RNumerator / Math.Sqrt(RDenom);
            rsquared = dblR * dblR;
            yintercept = meanY - ((sCo / ssX) * meanX);
            slope = sCo / ssX;
        }

        public static void Smooth(ref List<double?> data, double SmoothPercent)
        {
            if (SmoothPercent <= 0)
                return;

            //Dictionary<System.DateTime, double> output = new Dictionary<DateTime, double>();
            List<double?> output = new List<double?>();

            int smoothing = (int)(data.Count * SmoothPercent / 100.0);

            if (smoothing % 2 == 0)
                smoothing++; //make smoothing odd
            for (int k = 0; k < data.Count; k++)
            {
                double sum = 0;
                int count = 0;
                int start = (0 - smoothing / 2);
                int end = (smoothing / 2);
                int[] nearnesses = new int[smoothing];
                double[] targets = new double[smoothing];
                double[] weighted = new double[smoothing];
                for (int i = start, j = 0; i <= end; i++, j++)
                {
                    int target = k + i;
                    int distance = Math.Abs(i);
                    int nearness = (smoothing / 2) - distance + 1;
                    nearnesses[j] = nearness;
                    if (target >= 0 && target < data.Count)
                    {
                        double? element = data.ElementAt(target);
                        if (element != null)
                        {
                            double el = (double)element;
                            targets[j] = el;
                            weighted[j] = el * nearness;
                            sum += (el * nearness);
                            count += nearness;
                        }
                    }
                }
                double avg = sum / count;
                //DateTime at = data.ElementAt(k).Key;
                output.Add(avg);
            }
            data = output;
        }

        public static string MetaData(List<double?> vn)
        {
            List<double> v = new List<double>();
            foreach (double? d in vn)
                if (d.HasValue)
                    v.Add(d.Value);

            double avg = v.Average();
            double sd = Utils.StandardDeviation(v, true);

            string retval = $"Avg {avg:#,0.00} SD {sd:#,0.0}";
            return retval;
        }


        public static double StandardDeviation(List<double> valueList, bool fromMean)
        {
            if (valueList.Count <= 1)
                return 0;

            double mean = fromMean ? valueList.Average() : 1.0; //tempting to make this 1.0 
            double sum = 0;
            foreach (double value in valueList)
            {
                double diff = value - mean;
                double diffsq = Math.Pow(diff, 2);
                sum += diffsq;
            }

            int count = valueList.Count;
            double variance = sum / (count - 1);
            double sd = Math.Sqrt(variance);
            if (double.IsNaN(sd))
            {
                return 0;
            }
            else
            {
                return sd;
            }
            //double M = 0.0;
            //double S = 0.0;
            //int k = 1;
            //foreach (double value in valueList)
            //{
            //    double tmpM = M;
            //    M += (value - tmpM) / k;
            //    S += (value - tmpM) * (value - M);
            //    k++;
            //}
            //return Math.Sqrt(S / (k - 1));
        }

        public static double RmsSd(List<double> valueList)
        {
            if (valueList.Count <= 2)
                return 0;

            double sum = 0;
            for(int i=0; i < valueList.Count() -2; i++)
            {
                double sd = valueList[i + 1] - valueList[i];
                double sd2 = sd * sd;
                sum += sd2;
            }
            double meansq = sum / (valueList.Count() - 1);
            double rms = Math.Sqrt(meansq);
            return rms;
        }

    }
}
