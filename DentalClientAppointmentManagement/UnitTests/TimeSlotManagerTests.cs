using DentalClientAppointmentManagement.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class TimeSlotManagerTests
{
    // Тест проверяет кооректности генерации временных слотов и заполнение данных о бронированных слотах
    [Fact]
    public void GetListReadyToViewTimeSlots_ShouldReturnSlotsWithCorrectBookedStatus()
    {
        var manager = new TimeSlotManager();
        DateTime testDate = new DateTime(2026, 5, 27);
        int doctorId = 1;
        int procedureId = 1; 

        List<TimeSlot> result = manager.GetListReadyToViewTimeSlots(testDate, doctorId, procedureId);

        Assert.NotNull(result);
        Assert.True(result.Count > 0);

        foreach (var slot in result)
        {
            Assert.True(slot.StartTime < slot.EndTime);
            Assert.Equal(30, slot.DurationMinutes);
        }

        var bookedSlots = result.Where(s => s.IsBooked).ToList();
        foreach (var bookedSlot in bookedSlots)
        {
            Assert.False(string.IsNullOrEmpty(bookedSlot.BookedPatientName));
            Assert.False(string.IsNullOrEmpty(bookedSlot.BookedProcedureName));
        }
    }

    [Fact]
    public void GetFirstEmptySlot_ShouldReturnFirstFreeSlotAfterGivenTime()
    {
        var manager = new TimeSlotManager();
        DateTime targetDate = new DateTime(2026, 5, 27);
        TimeSpan fromTime = new TimeSpan(9, 45, 0);
        int doctorId = 1;
        int procedureId = 2; 

        var freeSlot = manager.GetFirstEmptySlot(targetDate, fromTime, doctorId, procedureId);

        Assert.NotNull(freeSlot);
        Assert.True(freeSlot >= targetDate.Add(fromTime));
    }
}