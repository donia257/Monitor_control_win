using System.IO;
using System.Runtime.Serialization;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Monitorian.Core;
using Monitorian.Core.Models;

namespace Monitorian.Test
{
	[TestClass]
	public class BrightnessTest
	{
		[DataTestMethod]
		[DataRow(50, 20, 80, 30, 90, 60)]
		[DataRow(65, 0, 100, 0, 100, 65)]
		[DataRow(10, 20, 80, 30, 90, 30)]
		[DataRow(95, 20, 80, 30, 90, 90)]
		[DataRow(50, 0, 100, 0, 51, 26)]
		public void LinkedBrightnessUsesTheSameFractionOfEachRange(
			int value, int sourceMin, int sourceMax, int targetMin, int targetMax, int expected)
		{
			Assert.AreEqual(expected, AppControllerCore.MapLinkedBrightness(value, sourceMin, sourceMax, targetMin, targetMax));
		}

		[DataContract]
		private class DesktopSettings : SettingsCore
		{
		}

		[TestMethod]
		public void BrightnessRoundTripsPerMonitorIncludingZeroAndCaseDifferences()
		{
			var settings = new DesktopSettings();
			settings.RememberBrightness("DISPLAY\\A", 61);
			settings.RememberBrightness("DISPLAY\\B", 0);
			settings.RememberBrightness("display\\a", 74);

			var loaded = RoundTrip(settings);
			// AppDataService uses the properties exposed by the concrete settings class.
			var property = typeof(DesktopSettings).GetProperty(nameof(SettingsCore.RememberedBrightness));
			var target = new DesktopSettings();
			property.SetValue(target, property.GetValue(loaded));
			Assert.AreEqual(2, target.RememberedBrightness.Count);
			Assert.AreEqual(74, target.RememberedBrightness["DISPLAY\\A"]);
			Assert.AreEqual(0, target.RememberedBrightness["display\\b"]);
		}

		[TestMethod]
		public void SettingsWithoutSavedBrightnessLoadWithoutAValueToRestore()
		{
			var settings = new DesktopSettings { EnablesUnison = true };
			var loaded = RoundTrip(settings);
			Assert.IsTrue(loaded.EnablesUnison);
			Assert.IsNull(loaded.RememberedBrightness);
		}

		private static DesktopSettings RoundTrip(DesktopSettings settings)
		{
			var serializer = new DataContractSerializer(typeof(DesktopSettings));
			using var stream = new MemoryStream();
			serializer.WriteObject(stream, settings);
			stream.Position = 0;
			return (DesktopSettings)serializer.ReadObject(stream);
		}
	}
}
