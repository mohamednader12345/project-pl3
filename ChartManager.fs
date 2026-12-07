namespace CinemaReservation

module ChartManager =

    let totalRows = 5
    let totalCols = 8

    let availableShowtimes =
        [ "04:00 PM - Action Premiere"
          "07:00 PM - Sci-Fi IMAX"
          "10:00 PM - Midnight Thriller" ]

    let createEmptyChart (rows: int) (cols: int) : SeatingChart =
        [ for r in 1..rows do
              for c in 1..cols do
                  yield ((r, c), Available) ]

    let createAllShowtimeCharts (showtimes: string list) (rows: int) (cols: int) : ShowtimeCharts =
        showtimes
        |> List.map (fun show -> (show, createEmptyChart rows cols))
        |> Map.ofList

    let applySavedTickets (savedTickets: Ticket list) (charts: ShowtimeCharts) : ShowtimeCharts =
        charts
        |> Map.map (fun showtime chart ->
            chart
            |> List.map (fun ((r, c), status) ->
                match savedTickets
                      |> List.tryFind (fun t -> t.Showtime = showtime && t.Row = r && t.Column = c)
                    with
                | Some ticket -> ((r, c), Reserved ticket)
                | None -> ((r, c), status)))

    let getChartForShowtime (showtime: string) (charts: ShowtimeCharts) : SeatingChart =
        match Map.tryFind showtime charts with
        | Some chart -> chart
        | None -> createEmptyChart totalRows totalCols

    let countSeatsByPredicate (predicate: SeatStatus -> bool) (chart: SeatingChart) : int =
        chart
        |> List.filter (fun (_, status) -> predicate status)
        |> List.length

    let countAvailable (chart: SeatingChart) : int =
        countSeatsByPredicate
            (function
            | Available -> true
            | Reserved _ -> false)
            chart

    let countReserved (chart: SeatingChart) : int =
        countSeatsByPredicate
            (function
            | Reserved _ -> true
            | Available -> false)
            chart