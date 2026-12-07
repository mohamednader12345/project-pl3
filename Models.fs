namespace CinemaReservation

type Ticket =
    { TicketId: string
      CustomerName: string
      Showtime: string
      Row: int
      Column: int
      BookedAt: string }

type SeatStatus =
    | Available
    | Reserved of Ticket


type SeatEntry = (int * int) * SeatStatus
type SeatingChart = SeatEntry list


type ShowtimeCharts = Map<string, SeatingChart>

type BookingOutcome =
    | BookingSuccess of updatedCharts: ShowtimeCharts * ticket: Ticket
    | SeatAlreadyTaken of existingTicket: Ticket
    | InvalidInput of reason: string