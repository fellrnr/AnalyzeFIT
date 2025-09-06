using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dynastream.Fit;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.Threading;

/*
http://www.cyclebikeapp.com/cyclebike-faqs/2017/2/24/secret-formula-for-garmin-fit-file-leftrightbalance-message
    ut I borrowed a Garmin and took some data with various percent power on left and right pedals and found the formula to be left_right_balance = right% + 128.

    Record Handler: Received 20 Mesg, it has global ID#Record
   Distance
      native: 0
	2nd SmO2 Sensor 1337 on R. Quad [%]: 52.6
	2nd THb Sensor 1337 on R. Quad [THb]: 15.49
	1st SmO2 Sensor 1371 on L. Quad [%]: 58.9
	1st THb Sensor 1371 on L. Quad [THb]: 12.34
OnMesg: Received Mesg with global ID#20, its name is Record
	Field0 Index0 ("Timestamp" Field#253) Value: 887724225 (raw value 887724225)
	Field1 Index0 ("Distance" Field#5) Value: 0 (raw value 0)
	Field2 Index0 ("Altitude" Field#2) Value: 211 (raw value 3555)
	Field3 Index0 ("Power" Field#7) Value: 0 (raw value 0)
	Field4 Index0 ("Temperature" Field#13) Value: 23 (raw value 23)
	Field5 Index0 ("CombinedPedalSmoothness" Field#47) Value: 107 (raw value 214)
	Field6 Index0 ("EnhancedAltitude" Field#78) Value: 211 (raw value 3555)
	Developer0 Field#32 Index0 ("2nd SmO2 Sensor 1337 on R. Quad") Value: 52.6 (raw value 52.6)
	Developer0 Field#33 Index0 ("2nd THb Sensor 1337 on R. Quad") Value: 15.49 (raw value 15.49)
	Developer1 Field#0 Index0 ("1st SmO2 Sensor 1371 on L. Quad") Value: 58.9 (raw value 58.9)
	Developer1 Field#1 Index0 ("1st THb Sensor 1371 on L. Quad") Value: 12.34 (raw value 12.34)
    */


namespace AnalyzeFIT
{
    public class ProcessFIT
    {
        public string file;
        public string path;
        public string summary;
        //StringBuilder debug = new StringBuilder();
        StringWriter SummaryFile = new StringWriter();

        SortedDictionary<string, string> DebugAnalysis = new SortedDictionary<string, string>();
        public System.DateTime StartTime;


        //public Dictionary<string, Dictionary<System.DateTime, double>> data = new Dictionary<string, Dictionary<System.DateTime, double>>();
        public SortedDictionary<string, List<double?>> data = new SortedDictionary<string, List<double?>>();


        public List<double?> DistanceMeters = new List<double?>();
        public List<System.DateTime> TimeStamps = new List<System.DateTime>();
        public List<double> ElapsedTime = new List<double>();
        double TotalStopped = 0;
        System.DateTime LastStop;

        public Dictionary<string, double> minimumsIgnoreZero = new Dictionary<string, double>();
        public Dictionary<string, double> minimums = new Dictionary<string, double>();
        public Dictionary<string, double> maximums = new Dictionary<string, double>();
        public List<System.DateTime> LapTimes = new List<System.DateTime>();
        private bool IsRunning = false;
        private List<string> ParserMasterFields = new List<string>();
        private Nullable<System.DateTime> ScratchTimestamp = null;
        private Dictionary<string, double> ParserRecord = new Dictionary<string, double>();
        public List<double> RRIntervalMsec = new List<double>();
        public string TRIMPv;
        string BestKeyForPower = null;
        public List<double> Laps = new List<double>();

        Stopwatch Overall = new Stopwatch();
        Stopwatch Sub_Enrich = new Stopwatch();
        Stopwatch Sub_OnMesg = new Stopwatch();
        Stopwatch Sub_OnFileIDMesg = new Stopwatch();
        Stopwatch Sub_OnMesgDefinition = new Stopwatch();
        Stopwatch Sub_OnUserProfileMesg = new Stopwatch();
        Stopwatch Sub_OnMonitoringMessage = new Stopwatch();
        Stopwatch Sub_OnDeviceInfoMessage = new Stopwatch();
        Stopwatch Sub_OnRecordMessage = new Stopwatch();

        private float LastLapTime = 0;
        public double PowerAtVO2max;

        public ProcessFIT(string filename, double PowerAtVO2max)
        {
            Overall.Start();
            this.PowerAtVO2max = PowerAtVO2max;
            if (!System.IO.File.Exists(filename))
            {
                MessageBox.Show("File " + filename + " not found");
                //throw new Exception("File " + filename + " not found");
                return;
            }
            path = filename;
            file = new FileInfo(filename).Name;


            using (FileStream fitSource = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                Decode decodeDemo = new Decode();
                MesgBroadcaster mesgBroadcaster = new MesgBroadcaster();

                // Connect the Broadcaster to our event (message) source (in this case the Decoder)
                decodeDemo.MesgEvent += mesgBroadcaster.OnMesg;
                decodeDemo.MesgDefinitionEvent += mesgBroadcaster.OnMesgDefinition;


                // Subscribe to message events of interest by connecting to the Broadcaster
                mesgBroadcaster.MesgEvent += new MesgEventHandler(OnMesg);
                mesgBroadcaster.MesgEvent += new MesgEventHandler(OnMesg_debug);


                mesgBroadcaster.FileIdMesgEvent += OnFileIDMesg;
                mesgBroadcaster.UserProfileMesgEvent += OnUserProfileMesg;
                mesgBroadcaster.MonitoringMesgEvent += OnMonitoringMessage;
                mesgBroadcaster.DeviceInfoMesgEvent += OnDeviceInfoMessage;

                ///generated
                ///
                //mesgBroadcaster.FileIdMesgEvent += OnFileIdMesgEvent;
                mesgBroadcaster.FileCreatorMesgEvent += OnFileCreatorMesgEvent;
                mesgBroadcaster.SoftwareMesgEvent += OnSoftwareMesgEvent;
                mesgBroadcaster.SlaveDeviceMesgEvent += OnSlaveDeviceMesgEvent;
                mesgBroadcaster.CapabilitiesMesgEvent += OnCapabilitiesMesgEvent;
                mesgBroadcaster.FileCapabilitiesMesgEvent += OnFileCapabilitiesMesgEvent;
                mesgBroadcaster.MesgCapabilitiesMesgEvent += OnMesgCapabilitiesMesgEvent;
                mesgBroadcaster.FieldCapabilitiesMesgEvent += OnFieldCapabilitiesMesgEvent;
                mesgBroadcaster.DeviceSettingsMesgEvent += OnDeviceSettingsMesgEvent;
                //mesgBroadcaster.UserProfileMesgEvent += OnUserProfileMesgEvent;
                mesgBroadcaster.HrmProfileMesgEvent += OnHrmProfileMesgEvent;
                mesgBroadcaster.SdmProfileMesgEvent += OnSdmProfileMesgEvent;
                mesgBroadcaster.BikeProfileMesgEvent += OnBikeProfileMesgEvent;
                mesgBroadcaster.ZonesTargetMesgEvent += OnZonesTargetMesgEvent;
                mesgBroadcaster.SportMesgEvent += OnSportMesgEvent;
                mesgBroadcaster.HrZoneMesgEvent += OnHrZoneMesgEvent;
                mesgBroadcaster.SpeedZoneMesgEvent += OnSpeedZoneMesgEvent;
                mesgBroadcaster.CadenceZoneMesgEvent += OnCadenceZoneMesgEvent;
                mesgBroadcaster.PowerZoneMesgEvent += OnPowerZoneMesgEvent;
                mesgBroadcaster.MetZoneMesgEvent += OnMetZoneMesgEvent;
                mesgBroadcaster.GoalMesgEvent += OnGoalMesgEvent;
                mesgBroadcaster.ActivityMesgEvent += OnActivityMesgEvent;
                mesgBroadcaster.SessionMesgEvent += OnSessionMesgEvent;
                mesgBroadcaster.LapMesgEvent += OnLapMesgEvent;
                mesgBroadcaster.LengthMesgEvent += OnLengthMesgEvent;
                mesgBroadcaster.RecordMesgEvent += OnRecordMesgEvent;
                mesgBroadcaster.EventMesgEvent += OnEventMesgEvent;
                //mesgBroadcaster.DeviceInfoMesgEvent += OnDeviceInfoMesgEvent;
                mesgBroadcaster.HrvMesgEvent += OnHrvMesgEvent;
                mesgBroadcaster.CourseMesgEvent += OnCourseMesgEvent;
                mesgBroadcaster.CoursePointMesgEvent += OnCoursePointMesgEvent;
                mesgBroadcaster.WorkoutMesgEvent += OnWorkoutMesgEvent;
                mesgBroadcaster.WorkoutStepMesgEvent += OnWorkoutStepMesgEvent;
                mesgBroadcaster.ScheduleMesgEvent += OnScheduleMesgEvent;
                mesgBroadcaster.TotalsMesgEvent += OnTotalsMesgEvent;
                mesgBroadcaster.WeightScaleMesgEvent += OnWeightScaleMesgEvent;
                mesgBroadcaster.BloodPressureMesgEvent += OnBloodPressureMesgEvent;
                mesgBroadcaster.MonitoringInfoMesgEvent += OnMonitoringInfoMesgEvent;
                //mesgBroadcaster.MonitoringMesgEvent += OnMonitoringMesgEvent;
                mesgBroadcaster.PadMesgEvent += OnPadMesgEvent;


                //sumarize this:
                mesgBroadcaster.RecordMesgEvent += OnRecordMessage;

                bool status = decodeDemo.IsFIT(fitSource);
                status &= decodeDemo.CheckIntegrity(fitSource);
                // Process the file
                if (status == true)
                {
                    decodeDemo.Read(fitSource);
                }
                else
                {
                    throw new Exception("Integrity Check Failed");
                }
                fitSource.Close();
            }

            //Clipboard.SetText(debug.ToString());

            foreach (KeyValuePair<string, int> kvp in MessageCounts)
                SummaryFile.WriteLine("Message " + kvp.Key + " count " + kvp.Value);
            foreach (KeyValuePair<string, int> kvp in FieldCounts)
                SummaryFile.WriteLine("Field " + kvp.Key + " count " + kvp.Value);

            string msg = "Analysis of file\r\n";
            msg += "Activity Type: " + activity + "\r\n";
            if (BikePower) msg += "Found BikePower sensor\r\n";
            if (Controllable) msg += "Found Controllable sensor\r\n";
            if (FitnessEquipmentDevices) msg += "Found FitnessEquipmentDevices sensor\r\n";
            if (BloodPressureMonitors) msg += "Found BloodPressureMonitors sensor\r\n";
            if (GeocacheTransmitters) msg += "Found GeocacheTransmitters sensor\r\n";
            if (EnvironmentSensors) msg += "Found EnvironmentSensors sensor\r\n";
            if (WeightSensors) msg += "Found WeightSensors sensor\r\n";
            if (HeartRateSensors) msg += "Found HeartRateSensors sensor\r\n";
            if (BikeSpeedandCadenceSensors) msg += "Found BikeSpeedandCadenceSensors sensor\r\n";
            if (BikeCadenceSensors) msg += "Found BikeCadenceSensors sensor\r\n";
            if (BikeSpeedSensors) msg += "Found BikeSpeedSensors sensor\r\n";
            if (StrideBasedSpeedAndDistanceSensors) msg += "Found StrideBasedSpeedAndDistanceSensors sensor\r\n";

            summary = msg + SummaryFile.ToString();
            Enrich();
            Overall.Stop();
        }


        public String GetSummary()
        {
            StringBuilder stringBuilder = new StringBuilder();
                
            foreach (KeyValuePair<string, string> kvp in DebugAnalysis)
            {
                stringBuilder.AppendLine(kvp.Value);
            }
            stringBuilder.AppendLine(this.SummaryFile.ToString());
            Clipboard.SetText(stringBuilder.ToString());
            return stringBuilder.ToString();
        }


        const int HrvWindowSec = 60 * 1000;

        void OnMesg(object sender, MesgEventArgs e)
        {
            Sub_OnMesg.Start();
            string messageName = e.mesg.Name;
            //debug will handle this - SummaryFile.WriteLine("OnMesg: Received Mesg with global ID#{0}, its name is {1}, its type is {2}", e.mesg.Num, activityType, nameof(e.mesg));

            if (e.mesg.Num == MesgNum.Hrv)
            {
                HrvMesg hrv = new HrvMesg(e.mesg);
                int numTime = hrv.GetNumTime();
                for (int i=0; i < numTime; i++)
                {
                    float? rr = hrv.GetTime(i);
                    if (rr != null && rr != 65535)
                    {
                        float rrmsec = (float)rr * 1000;
                        RRIntervalMsec.Add(rrmsec);
                        //SetupValue("Heart Rate Variability", rrmsec);
                        AddToParserRecords("r-r", rrmsec); //just add the records and the last one for the "record" time will be displayed. All data can be parsed
                        double sum = 0;
                        int end = RRIntervalMsec.Count-1;
                        while(end >= 0 && sum < HrvWindowSec)
                        {
                            sum += RRIntervalMsec[end--];
                        }
                        if (end >= 0)
                        {
                            List<double> window = RRIntervalMsec.GetRange(end, RRIntervalMsec.Count - end);
                            double avg = window.Average();
                            double sdnn = Utils.StandardDeviation(window, true);
                            double rmssd = Utils.RmsSd(window);
                            double sdnn_norm = sdnn / avg;
                            double rmssd_norm = rmssd / avg;
                            AddToParserRecords("avg(nn)", avg);
                            AddToParserRecords("sd(nn)", sdnn);
                            AddToParserRecords("rmssd(nn)", rmssd);
                            AddToParserRecords("sd(nn)/avg(nn)", sdnn_norm);
                            AddToParserRecords("rms(nn)/avg(nn)", rmssd_norm);
                        }
                    }
                }
            }

            if (e.mesg.Num == MesgNum.Lap)
            {
                if(String.IsNullOrEmpty(LapMessage))
                    LapMessage = "TotalDistance,LapTime\n";

                LapMesg lap = new LapMesg(e.mesg);
                LapTimes.Add(lap.GetStartTime().GetDateTime());
                if(lap.GetTotalDistance() != null)
                {
                    double TotalDistance = (double)lap.GetTotalDistance();
                    Laps.Add(TotalDistance);
                    float? GetTotalMovingTime = lap.GetTotalMovingTime();
                    float? GetTotalElapsedTime = lap.GetTotalElapsedTime();
                    float? GetTotalTimerTime = lap.GetTotalTimerTime();

                    float LapTime = 0;
                    if(lap.GetTotalMovingTime() != null)
                        LapTime = (float)lap.GetTotalMovingTime();
                    else if (lap.GetTotalElapsedTime() != null)
                        LapTime = (float)lap.GetTotalElapsedTime();


                    //double LapDistance = TotalDistance - LastLapTotalDistance;
                    //LastLapTotalDistance = TotalDistance;
                    LapMessage += String.Format("{0:0.0},{1:0.0}\n", TotalDistance, LapTime);
                }
            }

            foreach (var field in e.mesg.Fields)
            {
                string fieldName = field.GetName().ToString();
                if (fieldName.ToLower() == "unknown")
                {
                    fieldName = fieldName + "_" + field.Num;
                }
                string recordType = field.Num.ToString();

                for (int j = 0; j < field.GetNumValues(); j++)
                {
                    string fieldValue = field.GetValue(j).ToString();

                    if (messageName == "FileId")
                    {
                        if (fieldName == "TimeCreated")
                        {
                            Dynastream.Fit.DateTime dt = new Dynastream.Fit.DateTime(uint.Parse(fieldValue));
                            StartTime = dt.GetDateTime();
                            LastStop = StartTime;
                        }
                    }

                    if (messageName == "Record")
                    {

                        if (fieldName == "Timestamp")
                        {
                            Dynastream.Fit.DateTime dt = new Dynastream.Fit.DateTime(uint.Parse(fieldValue));
                            ScratchTimestamp = dt.GetDateTime();
                        }
                        else
                        {
                            Increment(FieldCounts, fieldName);
                            double value = double.Parse(fieldValue);
                            AddToParserRecords(fieldName, value);
                        }
                    }

                }

            }

            foreach (var field in e.mesg.DeveloperFields)
            {
                string fieldName;
                if(field.GetName() != null)
                {
                    fieldName = field.GetName().ToString();
                } else
                {
                    fieldName = "Missing!";
                }

                if(fieldName.ToLower() == "unknown")
                {
                    fieldName = fieldName + "_" + field.Num;
                }
                fieldName += " IQ";
                string recordType = field.Num.ToString();

                for (int j = 0; j < field.GetNumValues(); j++)
                {
                    string fieldValue = field.GetValue(j).ToString();

                    if (messageName == "Record")
                    {
                        double value = double.Parse(fieldValue);
                        while (ParserRecord.ContainsKey(fieldName))
                            fieldName = fieldName + "+";
                        ParserRecord.Add(fieldName, value);
                        if (!ParserMasterFields.Contains(fieldName))
                            ParserMasterFields.Add(fieldName);
                    }

                }

            }


            if (messageName == "Record")
            {
                if (ScratchTimestamp != null)
                {
                    //Dictionary<string, double> record = new Dictionary<string, double>();
                    //Dictionary<string, Dictionary<System.DateTime, double>> data = new Dictionary<string, Dictionary<System.DateTime, double>>();
                    //foreach (KeyValuePair<string, double> kvp in ScratchRecord)
                    System.DateTime ActualScratchTimestamp = (System.DateTime)ScratchTimestamp;
                    TimeStamps.Add(ActualScratchTimestamp);
                    double elapsed = (ActualScratchTimestamp - StartTime).TotalSeconds - TotalStopped;
                    ElapsedTime.Add(elapsed);
                    foreach (string Key in ParserMasterFields)
                    {
                        double? Value = null;
                        if (ParserRecord.ContainsKey(Key))
                            Value = ParserRecord[Key];
                        if (Key == "Distance")
                        {
                            DistanceMeters.Add(Value);
                        }
                        AddValue(Key, Value);
                    }
                }
                else
                {
                    //debug.Append("No timestamp");
                }
                ParserRecord.Clear();
            }
            
            if(ParserRecord.Count > 0)
            {
                //debug.Append("record full");
            }
            Sub_OnMesg.Stop();
        }

        private void AddToParserRecords(string fieldName, double value)
        {
            if(!ParserRecord.ContainsKey(fieldName))
                ParserRecord.Add(fieldName, value);
            if (!ParserMasterFields.Contains(fieldName))
                ParserMasterFields.Add(fieldName);
        }


        /*
         * 
2nd SmO2 Sensor 1337 on Location Not Set IQ
2nd THb Sensor 1337 on Location Not Set IQ
2nd O2Hb Sensor 1337 on Location Not Set IQ
2nd HHb Sensor 1337 on Location Not Set IQ
Slope

1st SmO2 Sensor 1371 on L. Quad IQ
1st THb Sensor 1371 on L. Quad IQ
2nd SmO2 Sensor 1337 on R. Quad IQ
2nd THb Sensor 1337 on R. Quad IQ
1st O2Hb Sensor 1371 on L. Quad IQ
1st HHb Sensor 1371 on L. Quad IQ
2nd O2Hb Sensor 1337 on R. Quad IQ
2nd HHb Sensor 1337 on R. Quad IQ

TotalHemoglobinConc
SaturatedHemoglobinPercent
*/
        const string LocationNotSet = " on Location Not Set";
        const string TotalHemoglobinConc = "TotalHemoglobinConc";
        const string SaturatedHemoglobinPercent = "SaturatedHemoglobinPercent";
        private void AddValue(string Key, double? Value)
        {
            if (Key.Contains(LocationNotSet))
                Key = Key.Replace(LocationNotSet, "");
            if (Key.Contains(TotalHemoglobinConc))
                Key = Key.Replace(TotalHemoglobinConc, "THb");
            if (Key.Contains(SaturatedHemoglobinPercent))
                Key = Key.Replace(SaturatedHemoglobinPercent, "SmO2");

            if (!data.ContainsKey(Key))
            {
                data.Add(Key, new List<double?>());
                minimums.Add(Key, double.MaxValue);
                minimumsIgnoreZero.Add(Key, double.MaxValue);
                maximums.Add(Key, double.MinValue);
            }
            if (Value != null)
            {
                if(Value != 0.0)
                    minimumsIgnoreZero[Key] = Math.Min(minimumsIgnoreZero[Key], (double)Value);
                minimums[Key] = Math.Min(minimums[Key], (double)Value);
                maximums[Key] = Math.Max(maximums[Key], (double)Value);
            }
            data[Key].Add(Value);
        }


        void OnMesg_debug(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine(string.Format(">>>> OnMesg (debug): Received Mesg with global ID# {0}, its name is {1}, class {2}", e.mesg.Num, e.mesg.Name, e.mesg.GetType()));
            int i = 0;
            foreach (Field field in e.mesg.Fields)
            {
                for (int j = 0; j < field.GetNumValues(); j++)
                {
                    String s = String.Format("Field {0} Index {1} (\"{2}\" Field #{4}) Value: {3} (raw value {5})",
                        i, j, field.GetName(), field.GetValue(j), field.Num, field.GetRawValue(j));
                    string k = "Field:" + i + ", value:" + j + ", name:" + field.GetName() + field.Num;
                    if (!DebugAnalysis.ContainsKey(k))
                    {
                        DebugAnalysis.Add(k, s);
                    }
                    if (field.GetName() == "Timestamp")
                    {
                        string fieldValue = field.GetValue(j).ToString();
                        Dynastream.Fit.DateTime dt = new Dynastream.Fit.DateTime(uint.Parse(fieldValue));
                        SummaryFile.WriteLine(string.Format("\ttimestamp {0}", dt.GetDateTime()));
                    }
                    else
                    {
                        SummaryFile.WriteLine(string.Format("\tField{0} Index{1} (\"{2}\" Field#{4}) Value: {3} (raw value {5})",
                        i,
                        j,
                        field.GetName(),
                        field.GetValue(j),
                        field.Num,
                        field.GetRawValue(j)));
                    }
                }

                i++;
            }

            foreach (var field in e.mesg.DeveloperFields)
            {
                for (int j = 0; j < field.GetNumValues(); j++)
                {
                    String s = String.Format("DevField {0} Index {1} (\"{2}\" Field #{4}) Value: {3} (raw value {5})",
                        0, j, field.GetName(), field.GetValue(j), field.Num, field.GetRawValue(j));
                    string k = "Field:" + i + ", value:" + j + ", name:" + field.GetName() + field.Num;
                    if (!DebugAnalysis.ContainsKey(k))
                    {
                        DebugAnalysis.Add(k, s);
                    }
                    SummaryFile.WriteLine("\tDeveloper{0} Field#{1} Index{2} (\"{3}\") Value: {4} (raw value {5})",
                        field.DeveloperDataIndex,
                        field.Num,
                        j,
                        field.Name,
                        field.GetValue(j),
                        field.GetRawValue(j));
                }
            }

        }


        void OnFileIDMesg(object sender, MesgEventArgs e)
        {
            Sub_OnFileIDMesg.Start();
            SummaryFile.WriteLine("FileIdHandler: Received {1} Mesg with global ID#{0}", e.mesg.Num, e.mesg.Name);
            FileIdMesg myFileId = (FileIdMesg)e.mesg;
            try
            {
                SummaryFile.WriteLine("\tType:          {0}", myFileId.GetType());
                SummaryFile.WriteLine("\tManufacturer:  {0}", myFileId.GetManufacturer());
                SummaryFile.WriteLine("\tDevice Name:   {0}", myFileId.GetProductNameAsString());
                SummaryFile.WriteLine("\tProduct:       {0}", myFileId.GetProduct());
                SummaryFile.WriteLine("\tSerialNumber   {0}", myFileId.GetSerialNumber());
                SummaryFile.WriteLine("\tNumber         {0}", myFileId.GetNumber());
                SummaryFile.WriteLine("\tTimeCreated    {0}", myFileId.GetTimeCreated().GetDateTime());

                //Make sure properties with sub properties arent null before trying to create objects based on them
                if (myFileId.GetTimeCreated() != null)
                {
                    Dynastream.Fit.DateTime dtTime = new Dynastream.Fit.DateTime(myFileId.GetTimeCreated().GetTimeStamp());
                }
            }
            catch (FitException exception)
            {
                SummaryFile.WriteLine("\tOnFileIDMesg Error {0}", exception.Message);
                SummaryFile.WriteLine("\t{0}", exception.InnerException);
            }
            Sub_OnFileIDMesg.Stop();
        }

        void OnUserProfileMesg(object sender, MesgEventArgs e)
        {
            Sub_OnUserProfileMesg.Start();
            SummaryFile.WriteLine("UserProfileHandler: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            UserProfileMesg myUserProfile = (UserProfileMesg)e.mesg;
            string friendlyName;
            try
            {
                try
                {
                    friendlyName = myUserProfile.GetFriendlyNameAsString();
                }
                catch (ArgumentNullException)
                {
                    //There is no FriendlyName property
                    friendlyName = "";
                }
                SummaryFile.WriteLine("\tFriendlyName \"{0}\"", friendlyName);
                SummaryFile.WriteLine("\tGender {0}", myUserProfile.GetGender().ToString());
                SummaryFile.WriteLine("\tAge {0}", myUserProfile.GetAge());
                SummaryFile.WriteLine("\tWeight  {0}", myUserProfile.GetWeight());
            }
            catch (FitException exception)
            {
                SummaryFile.WriteLine("\tOnUserProfileMesg Error {0}", exception.Message);
                SummaryFile.WriteLine("\t{0}", exception.InnerException);
            }
            Sub_OnUserProfileMesg.Stop();
        }

        void OnDeviceInfoMessage(object sender, MesgEventArgs e)
        {
            Sub_OnDeviceInfoMessage.Start();
            SummaryFile.WriteLine("DeviceInfoHandler: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            DeviceInfoMesg myDeviceInfoMessage = (DeviceInfoMesg)e.mesg;
            try
            {
                
                SummaryFile.WriteLine("\tTimestamp  {0}", myDeviceInfoMessage.GetTimestamp() == null ? "null" : myDeviceInfoMessage.GetTimestamp().GetDateTime().ToString());

                SummaryFile.WriteLine("\t GetAntDeviceNumber     {0}", myDeviceInfoMessage.GetAntDeviceNumber() == null ? "null" : myDeviceInfoMessage.GetAntDeviceNumber().ToString());
                SummaryFile.WriteLine("\t GetAntDeviceType       {0}", myDeviceInfoMessage.GetAntDeviceType() == null ? "null" : myDeviceInfoMessage.GetAntDeviceType().ToString());
                SummaryFile.WriteLine("\t GetAntNetwork          {0}", myDeviceInfoMessage.GetAntNetwork() == null ? "null" : myDeviceInfoMessage.GetAntNetwork().ToString());
                SummaryFile.WriteLine("\t GetAntplusDeviceType   {0}", myDeviceInfoMessage.GetAntplusDeviceType() == null ? "null" : myDeviceInfoMessage.GetAntplusDeviceType().ToString());
                SummaryFile.WriteLine("\t GetAntTransmissionType {0}", myDeviceInfoMessage.GetAntTransmissionType() == null ? "null" : myDeviceInfoMessage.GetAntTransmissionType().ToString());
                SummaryFile.WriteLine("\t GetBatteryStatus       {0}", myDeviceInfoMessage.GetBatteryStatus() == null ? "null" : myDeviceInfoMessage.GetBatteryStatus().ToString());
                SummaryFile.WriteLine("\t GetBatteryVoltage      {0}", myDeviceInfoMessage.GetBatteryVoltage() == null ? "null" : myDeviceInfoMessage.GetBatteryVoltage().ToString());
                SummaryFile.WriteLine("\t GetCumOperatingTime    {0}", myDeviceInfoMessage.GetCumOperatingTime() == null ? "null" : myDeviceInfoMessage.GetCumOperatingTime().ToString());
                //byte array - SummaryFile.WriteLine("\t GetDescriptor {0}", myDeviceInfoMessage.GetDescriptor() == null ? myDeviceInfoMessage.GetDescriptor()"null" : myDeviceInfoMessage.GetDescriptor());
                SummaryFile.WriteLine("\t GetDescriptorAsString  {0}", myDeviceInfoMessage.GetDescriptorAsString() == null ? "null" : myDeviceInfoMessage.GetDescriptorAsString());
                SummaryFile.WriteLine("\t GetDeviceIndex         {0}", myDeviceInfoMessage.GetDeviceIndex() == null ? "null" : myDeviceInfoMessage.GetDeviceIndex().ToString());
                SummaryFile.WriteLine("\t GetDeviceType          {0}", myDeviceInfoMessage.GetDeviceType() == null ? "null" : myDeviceInfoMessage.GetDeviceType().ToString());
                SummaryFile.WriteLine("\t GetDeviceType          {0}", myDeviceInfoMessage.GetDeviceType() == null ? "null" : ((DeviceType)myDeviceInfoMessage.GetDeviceType()).ToString());
                SummaryFile.WriteLine("\t GetGarminProduct       {0}", myDeviceInfoMessage.GetGarminProduct() == null ? "null" : myDeviceInfoMessage.GetGarminProduct().ToString());
                SummaryFile.WriteLine("\t GetHardwareVersion     {0}", myDeviceInfoMessage.GetHardwareVersion() == null ? "null" : myDeviceInfoMessage.GetHardwareVersion().ToString());
                SummaryFile.WriteLine("\t GetManufacturer        {0}", myDeviceInfoMessage.GetManufacturer() == null ? "null" : myDeviceInfoMessage.GetManufacturer().ToString());
                SummaryFile.WriteLine("\t GetProduct             {0}", myDeviceInfoMessage.GetProduct() == null ? "null" : myDeviceInfoMessage.GetProduct().ToString());
                //byte array - SummaryFile.WriteLine("\t GetProductName {0}", myDeviceInfoMessage.GetProductName() == null ? myDeviceInfoMessage.GetProductName()"null" : myDeviceInfoMessage.GetProductName());
                SummaryFile.WriteLine("\t GetProductNameAsString {0}", myDeviceInfoMessage.GetProductNameAsString() == null ? "null" : myDeviceInfoMessage.GetProductNameAsString());
                SummaryFile.WriteLine("\t GetSensorPosition      {0}", myDeviceInfoMessage.GetSensorPosition() == null ? "null" : myDeviceInfoMessage.GetSensorPosition().ToString());
                SummaryFile.WriteLine("\t GetSerialNumber        {0}", myDeviceInfoMessage.GetSerialNumber() == null ? "null" : myDeviceInfoMessage.GetSerialNumber().ToString());
                SummaryFile.WriteLine("\t GetSoftwareVersion     {0}", myDeviceInfoMessage.GetSoftwareVersion() == null ? "null" : myDeviceInfoMessage.GetSoftwareVersion().ToString());
                SummaryFile.WriteLine("\t GetSourceType          {0}", myDeviceInfoMessage.GetSourceType() == null ? "null" : myDeviceInfoMessage.GetSourceType().ToString());
                if(myDeviceInfoMessage.GetDeviceType() != null)
                {
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.BikePower)
                        BikePower = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.Controllable)
                        Controllable = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.FitnessEquipmentDevices)
                        FitnessEquipmentDevices = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.BloodPressureMonitors)
                        BloodPressureMonitors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.GeocacheTransmitters)
                        GeocacheTransmitters = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.EnvironmentSensors)
                        EnvironmentSensors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.WeightSensors)
                        WeightSensors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.HeartRateSensors)
                        HeartRateSensors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.BikeSpeedandCadenceSensors)
                        BikeSpeedandCadenceSensors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.BikeCadenceSensors)
                        BikeCadenceSensors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.BikeSpeedSensors)
                        BikeSpeedSensors = true;
                    if ((DeviceType)myDeviceInfoMessage.GetDeviceType() == DeviceType.StrideBasedSpeedAndDistanceSensors)
                        StrideBasedSpeedAndDistanceSensors = true;
                }
            }
            catch (FitException exception)
            {
                SummaryFile.WriteLine("\tOnDeviceInfoMesg Error {0}", exception.Message);
                SummaryFile.WriteLine("\t{0}", exception.InnerException);
            }
            Sub_OnDeviceInfoMessage.Stop();
        }

        bool BikePower = false;
        bool Controllable = false;
        bool FitnessEquipmentDevices = false;
        bool BloodPressureMonitors = false;
        bool GeocacheTransmitters = false;
        bool EnvironmentSensors = false;
        bool WeightSensors = false;
        bool HeartRateSensors = false;
        bool BikeSpeedandCadenceSensors = false;
        bool BikeCadenceSensors = false;
        bool BikeSpeedSensors = false;
        bool StrideBasedSpeedAndDistanceSensors = false;


        public enum DeviceType
        {
            BikePower = 11,
            Controllable = 16,
            FitnessEquipmentDevices = 17,
            BloodPressureMonitors = 18,
            GeocacheTransmitters = 19,
            EnvironmentSensors = 25,
            WeightSensors = 119,
            HeartRateSensors = 120,
            BikeSpeedandCadenceSensors = 121,
            BikeCadenceSensors = 122,
            BikeSpeedSensors = 123,
            StrideBasedSpeedAndDistanceSensors = 124,
            Unknown = -1,
        };

        void OnMonitoringMessage(object sender, MesgEventArgs e)
        {
            Sub_OnMonitoringMessage.Start();
            SummaryFile.WriteLine("MonitoringHandler: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            MonitoringMesg myMonitoringMessage = (MonitoringMesg)e.mesg;
            try
            {
                SummaryFile.WriteLine("\tTimestamp  {0}", myMonitoringMessage.GetTimestamp().GetDateTime());
                SummaryFile.WriteLine("\tActivityType {0}", myMonitoringMessage.GetActivityType());
                switch (myMonitoringMessage.GetActivityType()) // Cycles is a dynamic field
                {
                    case ActivityType.Walking:
                    case ActivityType.Running:
                        SummaryFile.WriteLine("\tSteps {0}", myMonitoringMessage.GetSteps());
                        break;
                    case ActivityType.Cycling:
                    case ActivityType.Swimming:
                        SummaryFile.WriteLine("\tStrokes {0}", myMonitoringMessage.GetStrokes());
                        break;
                    default:
                        SummaryFile.WriteLine("\tCycles {0}", myMonitoringMessage.GetCycles());
                        break;
                }
            }
            catch (FitException exception)
            {
                SummaryFile.WriteLine("\tOnDeviceInfoMesg Error {0}", exception.Message);
                SummaryFile.WriteLine("\t{0}", exception.InnerException);
            }
            Sub_OnMonitoringMessage.Stop();
        }


        Dictionary<string, int> MessageCounts = new Dictionary<string, int>();
        Dictionary<string, int> FieldCounts = new Dictionary<string, int>();

        private void Increment(Dictionary<string, int> counter, string key)
        {
            if (!counter.ContainsKey(key))
                counter.Add(key, 0);
            counter[key]++;
        }

        private void OnRecordMessage(object sender, MesgEventArgs e)
        {
            Sub_OnRecordMessage.Start();
            SummaryFile.WriteLine("Record Handler: Received {0} Mesg, it has global ID#{1}",
                e.mesg.Num,
                e.mesg.Name);
            Increment(MessageCounts, e.mesg.Name);

            var recordMessage = (RecordMesg)e.mesg;

            WriteFieldWithOverrides(recordMessage, RecordMesg.FieldDefNum.HeartRate);
            WriteFieldWithOverrides(recordMessage, RecordMesg.FieldDefNum.Cadence);
            WriteFieldWithOverrides(recordMessage, RecordMesg.FieldDefNum.Speed);
            WriteFieldWithOverrides(recordMessage, RecordMesg.FieldDefNum.Distance);

            WriteDeveloperFields(recordMessage);
            Sub_OnRecordMessage.Stop();
        }

        private void WriteDeveloperFields(Mesg mesg)
        {
            foreach (var devField in mesg.DeveloperFields)
            {
                string name;
                if (devField.GetNumValues() <= 0)
                {
                    continue;
                }

                if (devField.IsDefined)
                {
                    //SummaryFile.Write("\t{0}", devField.Name);
                    name = "Developer field " + devField.Name;

                    if (devField.Units != null)
                    {
                        name += " (" + devField.Units + ")";
                        //SummaryFile.Write(" [{0}]", devField.Units);
                    }
                    //SummaryFile.Write(": ");
                }
                else
                {
                    //SummaryFile.Write("\tUndefined Field: ");
                    name = "Undefined Field " + devField.Num;
                }
                Increment(FieldCounts, name);

                //SummaryFile.Write("{0}", devField.GetValue(0));
                //for (int i = 1; i < devField.GetNumValues(); i++)
                //{
                //    SummaryFile.Write(",{0}", devField.GetValue(i));
                //}

                //SummaryFile.WriteLine();

            }
        }


        private void WriteFieldWithOverrides(Mesg mesg, byte fieldNumber)
        {
            Field profileField = Profile.GetField(mesg.Num, fieldNumber);
            //bool nameWritten = false;

            if (null == profileField)
            {
                return;
            }

            Increment(FieldCounts, profileField.GetName());
            /*
            IEnumerable<FieldBase> fields = mesg.GetOverrideField(fieldNumber);

            foreach (FieldBase field in fields)
            {
                if (!nameWritten)
                {
                    SummaryFile.WriteLine("   {0}", profileField.GetName());
                    nameWritten = true;
                }

                if (field is Field)
                {
                    SummaryFile.WriteLine("      native: {0}", field.GetValue());
                }
                else
                {
                    SummaryFile.WriteLine("      override: {0}", field.GetValue());
                }
            }
            */
    }

        private void Enrich()
        {
            Sub_Enrich.Start();
            EnrichSmO2();
            EnrichSpeedPace(); //sets BestKeyForSpeed
            EnrichPower(); //sets BestKeyForPower, needs BestKeyForSpeed
            AddCardiactCost();
            EnrichAltitude();
            EnrichRunDynamics();
            FindTemps();
            Sub_Enrich.Stop();
        }

        const string SpeedKey = "Speed";
        const string EnhancedSpeedKey = "EnhancedSpeed";
        const string PaceKey = "Pace";
        string BestKeyForSpeed = null;

        private void EnrichSpeedPace()
        {
            if (data.ContainsKey(EnhancedSpeedKey))
            {
                BestKeyForSpeed = EnhancedSpeedKey;
            } 
            else if (data.ContainsKey(SpeedKey))
            {
                BestKeyForSpeed = SpeedKey;
            }
            if(BestKeyForSpeed != null)
            { 
                List<double?> output = new List<double?>();
                foreach(double? theSpeed in data[BestKeyForSpeed])
                {
                    if (theSpeed == null || theSpeed == 0 || double.IsNaN(theSpeed.Value) )
                    {
                        output.Add(null);
                    }
                    else
                    {
                        double pace = 26.8224 / (double)theSpeed; 
                        output.Add(pace);
                    }
                }
                AddDataStream(output, PaceKey);
            }
        }

        public StringBuilder tempModel { get; set; } = new StringBuilder();
        private void FindTemps()
        {
            string cKey = null;
            string sKey = null;
            string hsiKey = null;
            foreach (KeyValuePair<string, List<double?>> kvp in data)
            {
                if (kvp.Key.ToLower().Contains("_core_") && kvp.Value.Count > 0)
                {
                    cKey = kvp.Key;
                }
                if (kvp.Key.ToLower().Contains("_skin_") && kvp.Value.Count > 0)
                {
                    sKey = kvp.Key;
                }
                if (kvp.Key.ToLower().Contains("heat_strain") && kvp.Value.Count > 0)
                {
                    hsiKey = kvp.Key;
                }
            }
            if(cKey == null || sKey == null || hsiKey == null)
            {
                //no temps found
                return;
            }
            int limit = Math.Min(data[cKey].Count, Math.Min(data[sKey].Count, data[hsiKey].Count));
            double prevHsi = 0;
            for(int i = 0; i < limit; i++)
            {
                double? coreTemp = data[cKey][i];
                double? skinTemp = data[sKey][i];
                double? hsi = data[hsiKey][i];
                if (coreTemp == null || skinTemp == null || hsi == null)
                {
                    continue;
                }
                if(prevHsi == 0 && hsi > 0) //transitioned
                {
                    double avg = (coreTemp.Value + skinTemp.Value) /2.0;
                    tempModel.AppendLine(String.Format("{0:0.00},{1:0.00},{2:0.00}", coreTemp.Value, skinTemp.Value, avg));
                }
                prevHsi = hsi.Value;
            }

            bool didit = false;
            do
            {
                try
                {
                    string clip = Clipboard.GetText();
                    Clipboard.SetText(clip + tempModel.ToString());
                    didit = true;
                }
                catch (Exception ex)
                {
                    Thread.Sleep(1000);
                }
            } while (!didit);
        }

        const string HeartRateKey = "HeartRate";
        const string AvgHeartRateKey = "HeartRate/min";
        const string EfficiencyKey = "Efficiency";
        const string WBalanceKey = "WBalance";
        const string AvgEfficiencyKey = "Efficiency/min";
        const string AccumulatedPower = "accumulated";
        private void EnrichPower()
        {
            if (data.ContainsKey("Power"))
            {
                BestKeyForPower = "Power";
            }
            else if (data.ContainsKey("Power IQ"))
            {
                BestKeyForPower = "Power IQ";
            }
            else
            {
                foreach (KeyValuePair<string, List<double?>> kvp in data)
                {
                    if (kvp.Key.ToLower().Contains("power") && kvp.Value.Count > 0 && !kvp.Key.ToLower().Contains(AccumulatedPower))
                    {
                        BestKeyForPower = kvp.Key;
                        break;
                    }
                }
            }
            if (BestKeyForPower != null && data.ContainsKey(HeartRateKey))
            {
                List<double?> powerBySecond = new List<double?>();
                List<double?> heartRateBySecond = new List<double?>();
                Dictionary<System.DateTime, double?> timeToPowerSec = Utils.PopulatePerSecond(data[BestKeyForPower], TimeStamps, powerBySecond);
                Dictionary<System.DateTime, double?> timeToHrSec = Utils.PopulatePerSecond(data[HeartRateKey], TimeStamps, heartRateBySecond);

                AddEfficiency(timeToPowerSec, timeToHrSec);

                //List<double?> avgEfficency = Utils.MinuteAverages(newEfficency, TimeStamps);
                //AddDataStream(avgEfficency, AvgEfficiencyKey);

                relationships = Utils.OptimizeLinearRegression(powerBySecond, heartRateBySecond, 120);
            }

            if (BestKeyForPower != null && BestKeyForSpeed != null)
            {
                List<double?> PowerBySecond = new List<double?>();
                List<double?> SpeedBySecond = new List<double?>();
                Dictionary<System.DateTime, double?> timeToPowerSec = Utils.PopulatePerSecond(data[BestKeyForPower], TimeStamps, PowerBySecond);
                Dictionary<System.DateTime, double?> timeToSpeedSec = Utils.PopulatePerSecond(data[BestKeyForSpeed], TimeStamps, SpeedBySecond);

                AddJoules(timeToPowerSec, timeToSpeedSec);
            }


            if (data.ContainsKey(HeartRateKey))
            {
                List<double?> avgHR = Utils.MinuteAverages(data[HeartRateKey], TimeStamps);
                AddDataStream(avgHR, AvgHeartRateKey);
            }

            EnrichTRIMPv();
        }

        private void AddCardiactCost()
        {
            if (BestKeyForSpeed != null && data.ContainsKey(HeartRateKey))
            {
                List<double?> PowerBySecond = new List<double?>();
                List<double?> HeartRateBySecond = new List<double?>();
                Dictionary<System.DateTime, double?> TimeToSpeedSec = Utils.PopulatePerSecond(data[BestKeyForSpeed], TimeStamps, PowerBySecond);
                Dictionary<System.DateTime, double?> TimeToHrSec = Utils.PopulatePerSecond(data[HeartRateKey], TimeStamps, HeartRateBySecond);

                List<double?> newCardiacCost = new List<double?>();

                foreach (System.DateTime dt in TimeStamps)
                {
                    double? speedn = TimeToSpeedSec[dt];
                    double? hrn = TimeToHrSec[dt];
                    if (speedn == null || hrn == null)
                    {
                        newCardiacCost.Add(null);
                    }
                    else
                    {
                        double speed = (double)speedn;
                        double hr = (double)hrn;
                        double cc = hr / speed * 6000.0;
                        newCardiacCost.Add(cc);
                    }
                }

                AddDataStream(newCardiacCost, "Cardiac Cost");


            }

            if (data.ContainsKey(HeartRateKey))
            {
                List<double?> avgHR = Utils.MinuteAverages(data[HeartRateKey], TimeStamps);
                AddDataStream(avgHR, AvgHeartRateKey);
            }

        }


        double weight = 136.0 / 2.2;  
        double ZeroPowerHR = 45;
        List<double> pwrdelay = null;
        int  HrPwrSmoothing =  60;
        int HrPwrDelay = 20;

        private void AddEfficiency(Dictionary<System.DateTime, double?> timeToPowerSec, Dictionary<System.DateTime, double?> timeToHrSec)
        {
            double smoothhr=0;
            double smoothpwr=0;
            List<double?> newEfficency = new List<double?>();
            List<double?> newHrPwr = new List<double?>();
            List<double?> newSmoothHR = new List<double?>();
            List<double?> newSmoothPwr = new List<double?>();

            foreach (System.DateTime dt in TimeStamps)
            {
                double? pwrn = timeToPowerSec[dt];
                double? hrn = timeToHrSec[dt];
                if (pwrn == null || hrn == null)
                {
                    newEfficency.Add(null);
                    newHrPwr.Add(null);
                    newSmoothHR.Add(null);
                    newSmoothPwr.Add(null);
                }
                else
                {
                    double pwr = (double)pwrn;
                    double hr = (double)hrn;
                    double ef = (pwr / 64) / (hr - 40) * 1000.0;
                    newEfficency.Add(ef);

                    if (pwrdelay == null)
                    {
                        pwrdelay = new List<double>();
                        for (var i = 0; i < HrPwrDelay; i++)
                        {
                            pwrdelay.Add(pwr); //populate
                        }
                        smoothhr = hr;
                        smoothpwr = pwr;
                    }

                    double delayedpwr = pwrdelay[0];
                    pwrdelay.RemoveAt(0);
                    pwrdelay.Add(pwr);

                    smoothhr = (smoothhr * (HrPwrSmoothing - 1.0) / HrPwrSmoothing) + hr / HrPwrSmoothing;
                    smoothpwr = (smoothpwr * (HrPwrSmoothing - 1.0) / HrPwrSmoothing) + delayedpwr / HrPwrSmoothing;

                    double pwrMw = smoothpwr * 1000.0;
                    double pwkg = (pwrMw / weight);
                    double deltahr = (smoothhr - ZeroPowerHR);
                    double hrpw = pwkg / deltahr;

                    newHrPwr.Add(hrpw);
                    newSmoothHR.Add(smoothhr);
                    newSmoothPwr.Add(smoothpwr);
                }
            }

            AddDataStream(newEfficency, EfficiencyKey);
            AddDataStream(newHrPwr, "HrPwr");
            AddDataStream(newSmoothHR, "SmoothHR");
            AddDataStream(newSmoothPwr, "SmoothPwr");
        }

        private void AddJoules(Dictionary<System.DateTime, double?> timeToPowerSec, Dictionary<System.DateTime, double?> timeToSpeedSec)
        {
            List<double?> julesPerKgPerMeter = new List<double?>();

            foreach (System.DateTime dt in TimeStamps)
            {
                double? power = timeToPowerSec[dt];
                double? speed = timeToSpeedSec[dt];
                if (power == null || speed == null || speed == 0 || double.IsNaN(power.Value) || double.IsNaN(speed.Value))
                {
                    julesPerKgPerMeter.Add(null);
                }
                else
                {
                    double joules = power.Value; //one second, watts = jules
                    double joulesPerKg = joules / 60.0; //hard code my weight, TODO: Make configurable
                    double joulesPerKgPerMeter = joulesPerKg / speed.Value; //meters per second for one second

                    julesPerKgPerMeter.Add(joulesPerKgPerMeter);
                }
            }

            AddDataStream(julesPerKgPerMeter, "Joules Per Kg Per Meter");
        }


        public void EnrichTRIMPv()
        {
            if (BestKeyForPower != null && data.ContainsKey(BestKeyForPower))
            {
                List<double?> WBalance = WPrime.WPrimeCurve(data[BestKeyForPower], 20000, PowerAtVO2max);
                AddDataStream(WBalance, WBalanceKey);

                TRIMPv = Utils.TRIMPv(data[BestKeyForPower], WBalance, TimeStamps, PowerAtVO2max);

            }

        }

        private void AddDataStream(List<double?> newEfficency, string name)
        {
            name = "AnalyzeFIT->" + name;
            if (data.ContainsKey(name))
                data[name] = newEfficency;
            else
                data.Add(name, newEfficency);

            double min = double.MaxValue;
            double max = double.MinValue;
            foreach (double? d in newEfficency)
            {
                if (d != null)
                {
                    min = Math.Min((double)d, min);
                    max = Math.Max((double)d, max);
                }
            }

            minimums[name] = min;
            maximums[name] = max;
        }

        public string relationships = "None Found";
        public string LapMessage = "";

        private void EnrichAltitude()
        {
            string AltitudeKey = "Altitude";
            string EnhancedAltitudeKey = "EnhancedAltitude";
            string BestKeyForAltitude = null;

            if (data.ContainsKey(EnhancedAltitudeKey))
            {
                BestKeyForAltitude = EnhancedAltitudeKey;
            }
            else if (data.ContainsKey(AltitudeKey))
            {
                BestKeyForAltitude = AltitudeKey;
            }


            string slope = "AnalyzeFIT->Slope";
            if (BestKeyForAltitude != null)
            {
                List<double?> simple = Utils.SimpleSlope(data[BestKeyForAltitude], DistanceMeters);
                AddDataStream(simple, "SimpleSlope");


                List<double?> newslope = Utils.Slope(data[BestKeyForAltitude], DistanceMeters, TimeStamps, StartTime);
                data.Add(slope, newslope);
                minimums[slope] = -100;
                maximums[slope] = 100;

                double min = double.MaxValue;
                double max = double.MinValue;
                foreach (double? d in newslope)
                {
                    if (d != null)
                    {
                        min = Math.Min((double)d, min);
                        max = Math.Max((double)d, max);
                    }
                }
                minimums[slope] = (double)min;
                maximums[slope] = (double)max;
            }

        }

        private void EnrichRunDynamics()
        {
            string VOKey = "VerticalOscillation";
            string filtered = "FilteredVerticalOscillation";
            if (data.ContainsKey(VOKey))
            {

                List<double?> vo = data[VOKey];
                List<double?> vof = new List<double?>();

                foreach (double? d in vo)
                {
                    if (d != null && d < 150)
                    {
                        vof.Add(d);
                    }
                    else
                    {
                        vof.Add(null);
                    }
                }
                AddDataStream(vof, filtered);
            }

        }


        private void EnrichSmO2()
        {
            //1st SmO2 Sensor 1371 on L. Quad (%) 
            //1st THb Sensor 1371 on L. Quad (THb)
            //SaturatedHemoglobinPercent
            //TotalHemoglobinConc
            string smo2 = "SaturatedHemoglobinPercent";
            string thb = "TotalHemoglobinConc";

            //data = new Dictionary<string, Dictionary<System.DateTime, double>>();
            if (data.ContainsKey(smo2) && data.ContainsKey(thb))
                EnrichSmO2(data[smo2], data[thb], smo2, thb, "O2Hb", "HHb");

            List<string> smo2s = new List<string>();
            foreach (KeyValuePair<string, List<double?>> kvp in data)
            {
                if (kvp.Key.Contains("SmO2 Sensor"))
                {
                    smo2s.Add(kvp.Key);
                }
            }
            foreach (string smo2key in smo2s)
            {
                string matching_thb = smo2key.Replace("SmO2", "THb");
                string matching_o2hb = smo2key.Replace("SmO2", "O2Hb");
                string matching_hhb = smo2key.Replace("SmO2", "HHb");
                EnrichSmO2(data[smo2key], data[matching_thb], smo2key, matching_thb, matching_o2hb, matching_hhb);
            }

        }
        //private void EnrichSmO2(Dictionary<System.DateTime, double> smo2_list, Dictionary<System.DateTime, double> thb_list, string smo2_key, string thb_key, string O2Hb_key, string HHb_key)
        private void EnrichSmO2(List<double?> smo2_list, List<double?> thb_list, string smo2_key, string thb_key, string O2Hb_key, string HHb_key)
        {
            data.Add(O2Hb_key, new List<double?>());
            data.Add(HHb_key, new List<double?>());

            //minimums[smo2_key] = 0;
            //maximums[smo2_key] = 100;

            double min = double.MaxValue;
            double minIZ = double.MaxValue;
            //foreach (double? Value in smo2_list)
            for (int record = 0; record < smo2_list.Count; record++)
            {
                if (smo2_list[record] != null && thb_list[record] != null)
                {
                    double smo2 = (double)smo2_list[record] / 100.0;
                    double thb = (double)thb_list[record];
                    double o2hb = smo2 * thb;
                    double hhb = (1.0 - smo2) * thb;
                    data[O2Hb_key].Add(o2hb);
                    data[HHb_key].Add(hhb);
                    min = Math.Min(min, o2hb);
                    min = Math.Min(min, hhb);
                    if(o2hb != 0 && hhb != 0)
                    {
                        minIZ = Math.Min(min, o2hb);
                        minIZ = Math.Min(min, hhb);
                    }
                }
            }
            //min = 0;//force to zero scale
            //minimums[thb_key] = min;
            minimums[O2Hb_key] = min;
            minimums[HHb_key] = min;

            //minimumsIgnoreZero[thb_key] = minIZ;
            minimumsIgnoreZero[O2Hb_key] = minIZ;
            minimumsIgnoreZero[HHb_key] = minIZ;

            maximums[O2Hb_key] = maximums[thb_key];
            maximums[HHb_key] = maximums[thb_key];
        }


        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////



        void OnFileIdMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("FileIdMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            FileIdMesg myFileIdMesg = (FileIdMesg)e.mesg;
        }

        void OnFileCreatorMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("FileCreatorMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            FileCreatorMesg myFileCreatorMesg = (FileCreatorMesg)e.mesg;
        }

        void OnSoftwareMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("SoftwareMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            SoftwareMesg mySoftwareMesg = (SoftwareMesg)e.mesg;
        }

        void OnSlaveDeviceMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("SlaveDeviceMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            SlaveDeviceMesg mySlaveDeviceMesg = (SlaveDeviceMesg)e.mesg;
        }

        void OnCapabilitiesMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("CapabilitiesMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            CapabilitiesMesg myCapabilitiesMesg = (CapabilitiesMesg)e.mesg;
        }

        void OnFileCapabilitiesMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("FileCapabilitiesMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            FileCapabilitiesMesg myFileCapabilitiesMesg = (FileCapabilitiesMesg)e.mesg;
        }

        void OnMesgCapabilitiesMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("MesgCapabilitiesMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            MesgCapabilitiesMesg myMesgCapabilitiesMesg = (MesgCapabilitiesMesg)e.mesg;
        }

        void OnFieldCapabilitiesMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("FieldCapabilitiesMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            FieldCapabilitiesMesg myFieldCapabilitiesMesg = (FieldCapabilitiesMesg)e.mesg;
        }

        void OnDeviceSettingsMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("DeviceSettingsMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            DeviceSettingsMesg myDeviceSettingsMesg = (DeviceSettingsMesg)e.mesg;


            SummaryFile.WriteLine("GetActiveTimeZone {0}", myDeviceSettingsMesg.GetActiveTimeZone());
            SummaryFile.WriteLine("GetActivityTrackerEnabled {0}", myDeviceSettingsMesg.GetActivityTrackerEnabled());
            SummaryFile.WriteLine("GetAutoActivityDetect {0}", myDeviceSettingsMesg.GetAutoActivityDetect());
            SummaryFile.WriteLine("GetAutoSyncFrequency {0}", myDeviceSettingsMesg.GetAutoSyncFrequency());
            SummaryFile.WriteLine("GetAutosyncMinSteps {0}", myDeviceSettingsMesg.GetAutosyncMinSteps());
            SummaryFile.WriteLine("GetAutosyncMinTime {0}", myDeviceSettingsMesg.GetAutosyncMinTime());
            SummaryFile.WriteLine("GetBacklightMode {0}", myDeviceSettingsMesg.GetBacklightMode());
            SummaryFile.WriteLine("GetBleAutoUploadEnabled {0}", myDeviceSettingsMesg.GetBleAutoUploadEnabled());
            SummaryFile.WriteLine("GetClockTime {0}", myDeviceSettingsMesg.GetClockTime());
            SummaryFile.WriteLine("GetDateMode {0}", myDeviceSettingsMesg.GetDateMode());
            SummaryFile.WriteLine("GetDisplayOrientation {0}", myDeviceSettingsMesg.GetDisplayOrientation());
            SummaryFile.WriteLine("GetLactateThresholdAutodetectEnabled {0}", myDeviceSettingsMesg.GetLactateThresholdAutodetectEnabled());
            SummaryFile.WriteLine("GetMountingSide {0}", myDeviceSettingsMesg.GetMountingSide());
            SummaryFile.WriteLine("GetMoveAlertEnabled {0}", myDeviceSettingsMesg.GetMoveAlertEnabled());
            SummaryFile.WriteLine("GetNumberOfScreens {0}", myDeviceSettingsMesg.GetNumberOfScreens());
            SummaryFile.WriteLine("GetNumDefaultPage {0}", myDeviceSettingsMesg.GetNumDefaultPage());
            SummaryFile.WriteLine("GetNumPagesEnabled {0}", myDeviceSettingsMesg.GetNumPagesEnabled());
            SummaryFile.WriteLine("GetNumTimeMode {0}", myDeviceSettingsMesg.GetNumTimeMode());
            SummaryFile.WriteLine("GetNumTimeOffset {0}", myDeviceSettingsMesg.GetNumTimeOffset());
            SummaryFile.WriteLine("GetNumTimeZoneOffset {0}", myDeviceSettingsMesg.GetNumTimeZoneOffset());
            SummaryFile.WriteLine("GetSmartNotificationDisplayOrientation {0}", myDeviceSettingsMesg.GetSmartNotificationDisplayOrientation());
            SummaryFile.WriteLine("GetTapInterface {0}", myDeviceSettingsMesg.GetTapInterface());
        }

        //void OnUserProfileMesgEvent(object sender, MesgEventArgs e)
        //{
        //    SummaryFile.WriteLine("UserProfileMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
        //    UserProfileMesg myUserProfileMesg = (UserProfileMesg)e.mesg;
        //}


        private void PrintProperties(Object myObj)
        {
            foreach (var prop in myObj.GetType().GetProperties())
            {
                SummaryFile.WriteLine(prop.Name + ": " + prop.GetValue(myObj, null));
            }

            foreach (var field in myObj.GetType().GetFields())
            {
                SummaryFile.WriteLine(field.Name + ": " + field.GetValue(myObj));
            }
        }

        void OnHrmProfileMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("HrmProfileMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            HrmProfileMesg myHrmProfileMesg = (HrmProfileMesg)e.mesg;
        }

        void OnSdmProfileMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("SdmProfileMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            SdmProfileMesg mySdmProfileMesg = (SdmProfileMesg)e.mesg;
        }

        void OnBikeProfileMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("BikeProfileMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            BikeProfileMesg myBikeProfileMesg = (BikeProfileMesg)e.mesg;
        }

        void OnZonesTargetMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("ZonesTargetMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            ZonesTargetMesg myZonesTargetMesg = (ZonesTargetMesg)e.mesg;
        }

        string activity = "Unknown";
        void OnSportMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("SportMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            SportMesg mySportMesg = (SportMesg)e.mesg;
            Sport? aSport = mySportMesg.GetSport();
            if (aSport != null)
                activity = aSport.ToString();
        }

        void OnHrZoneMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("HrZoneMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            HrZoneMesg myHrZoneMesg = (HrZoneMesg)e.mesg;
        }

        void OnSpeedZoneMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("SpeedZoneMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            SpeedZoneMesg mySpeedZoneMesg = (SpeedZoneMesg)e.mesg;
        }

        void OnCadenceZoneMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("CadenceZoneMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            CadenceZoneMesg myCadenceZoneMesg = (CadenceZoneMesg)e.mesg;
        }

        void OnPowerZoneMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("PowerZoneMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            PowerZoneMesg myPowerZoneMesg = (PowerZoneMesg)e.mesg;
        }

        void OnMetZoneMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("MetZoneMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            MetZoneMesg myMetZoneMesg = (MetZoneMesg)e.mesg;
        }

        void OnGoalMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("GoalMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            GoalMesg myGoalMesg = (GoalMesg)e.mesg;
        }

        void OnActivityMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("ActivityMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            ActivityMesg myActivityMesg = (ActivityMesg)e.mesg;
        }

        void OnSessionMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("SessionMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            SessionMesg mySessionMesg = (SessionMesg)e.mesg;
        }

        void OnLapMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("LapMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            LapMesg myLapMesg = (LapMesg)e.mesg;
        }

        void OnLengthMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("LengthMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            LengthMesg myLengthMesg = (LengthMesg)e.mesg;
        }

        void OnRecordMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("RecordMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            RecordMesg myRecordMesg = (RecordMesg)e.mesg;
        }

        void OnEventMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("EventMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            EventMesg myEventMesg = (EventMesg)e.mesg;

            if (myEventMesg.GetEventType() != null)
            {
                SummaryFile.WriteLine(">>GetEventType is {0}", myEventMesg.GetEventType().ToString());
                if (myEventMesg.GetEventType() == EventType.StopAll || myEventMesg.GetEventType() == EventType.Stop || myEventMesg.GetEventType() == EventType.StopDisable || myEventMesg.GetEventType() == EventType.StopDisableAll)
                {
                    if (IsRunning)
                        LastStop = myEventMesg.GetTimestamp().GetDateTime();
                    IsRunning = false;
                }
                if (myEventMesg.GetEventType() == EventType.Start)
                {
                    if (!IsRunning)
                    {
                        System.DateTime ReStartTime = myEventMesg.GetTimestamp().GetDateTime();
                        double stoppage = (ReStartTime - LastStop).TotalSeconds;
                        TotalStopped += stoppage;
                    }
                    IsRunning = true;
                }
            }
            //if (myEventMesg.GetTimerTrigger() != null)
            //{
            //    SummaryFile.WriteLine(">>TimerTrigger is {0}", myEventMesg.GetTimerTrigger().ToString());
            //}
        }

        //void OnDeviceInfoMesgEvent(object sender, MesgEventArgs e)
        //{
        //    SummaryFile.WriteLine("DeviceInfoMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
        //    DeviceInfoMesg myDeviceInfoMesg = (DeviceInfoMesg)e.mesg;
        //}

        void OnHrvMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("HrvMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            HrvMesg myHrvMesg = (HrvMesg)e.mesg;
            //PrintProperties(myHrvMesg);
        }

        void OnCourseMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("CourseMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            CourseMesg myCourseMesg = (CourseMesg)e.mesg;
        }

        void OnCoursePointMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("CoursePointMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            CoursePointMesg myCoursePointMesg = (CoursePointMesg)e.mesg;
        }

        void OnWorkoutMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("WorkoutMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            WorkoutMesg myWorkoutMesg = (WorkoutMesg)e.mesg;
        }

        void OnWorkoutStepMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("WorkoutStepMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            WorkoutStepMesg myWorkoutStepMesg = (WorkoutStepMesg)e.mesg;
        }

        void OnScheduleMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("ScheduleMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            ScheduleMesg myScheduleMesg = (ScheduleMesg)e.mesg;
        }

        void OnTotalsMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("TotalsMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            TotalsMesg myTotalsMesg = (TotalsMesg)e.mesg;
        }

        void OnWeightScaleMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("WeightScaleMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            WeightScaleMesg myWeightScaleMesg = (WeightScaleMesg)e.mesg;
        }

        void OnBloodPressureMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("BloodPressureMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            BloodPressureMesg myBloodPressureMesg = (BloodPressureMesg)e.mesg;
        }

        void OnMonitoringInfoMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("MonitoringInfoMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            MonitoringInfoMesg myMonitoringInfoMesg = (MonitoringInfoMesg)e.mesg;
        }

        void OnMonitoringMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("MonitoringMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            MonitoringMesg myMonitoringMesg = (MonitoringMesg)e.mesg;
        }

        void OnPadMesgEvent(object sender, MesgEventArgs e)
        {
            SummaryFile.WriteLine("PadMesgEvent: Received {1} Mesg, it has global ID#{0}", e.mesg.Num, e.mesg.Name);
            PadMesg myPadMesg = (PadMesg)e.mesg;
        }





    }
}
