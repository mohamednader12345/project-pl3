namespace CinemaReservation

open System

module BookingEngine =

    let generateUniqueTicketId () : string =
        let datePart = DateTime.Now.ToString("yyyyMMdd")

        let randomPart =
            Guid
                .NewGuid()
                .ToString("N")
                .Substring(0, 6)
                .ToUpper()

        sprintf "TKT-%s-%s" datePart randomPart

    type BookingValidator = string -> string -> int -> int -> Result<unit, string>

    let validateBookingInput: BookingValidator =
        fun customerName showtime row col ->
            if String.IsNullOrWhiteSpace(customerName) then
                Error "Please enter the customer's name."
            elif String.IsNullOrWhiteSpace(showtime) then
                Error "Please select a showtime."
            elif row < 1
                 || row > ChartManager.totalRows
                 || col < 1
                 || col > ChartManager.totalCols then
                Error(
                    sprintf
                        "Invalid seat index. Rows must be 1-%d and Columns must be 1-%d."
                        ChartManager.totalRows
                        ChartManager.totalCols
                )
            else
                Ok()

    let bookSeat
        (validator: BookingValidator)
        (customerName: string)
        (showtime: string)
        (row: int)
        (col: int)
        (charts: ShowtimeCharts)
        : BookingOutcome =

        match validator customerName showtime row col with
        | Error msg -> InvalidInput msg
        | Ok () ->
            match Map.tryFind showtime charts with
            | None -> InvalidInput "Selected showtime does not exist."
            | Some currentShowChart ->
                let targetSeat =
                    currentShowChart
                    |> List.tryFind (fun ((r, c), _) -> r = row && c = col)

                match targetSeat with
                | None -> InvalidInput "Selected seat does not exist."
                | Some (_, Reserved existingTicket) ->
                    SeatAlreadyTaken existingTicket
                | Some (_, Available) ->
                    let newTicket =
                        { TicketId = generateUniqueTicketId ()
                          CustomerName = customerName.Trim()
                          Showtime = showtime
                          Row = row
                          Column = col
                          BookedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }

                    let updatedShowChart =
                        currentShowChart
                        |> List.map (fun ((r, c), status) ->
                            if r = row && c = col then
                                ((r, c), Reserved newTicket)
                            else
                                ((r, c), status))

                    let updatedAllCharts = Map.add showtime updatedShowChart charts
                    BookingSuccess(updatedAllCharts, newTicket)