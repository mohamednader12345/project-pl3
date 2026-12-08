namespace CinemaReservation
open System
open System.Drawing
open System.Windows.Forms

module Program =

    let showTicketsDialog (summaryText: string) =
        use dialog =
            new Form(
                Text = "Saved Tickets (tickets.txt)",
                Size = Size(680, 420),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            )

        let txtTickets =
            new TextBox(
                Text = summaryText,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.White
            )

        dialog.Controls.Add(txtTickets)
        dialog.ShowDialog() |> ignore

    let createMainForm () : Form =
        let form =
            new Form(
                Text = "Cinema Seat Reservation System - F# (PL-3)",
                Size = Size(940, 600),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false,
                BackColor = Color.White
            )

        let fontRegular = new Font("Segoe UI", 9.5f, FontStyle.Regular)
        let fontBold = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        let fontTitle = new Font("Segoe UI", 16.0f, FontStyle.Bold)

        let savedTickets = Storage.loadSavedTickets ()

        let mutable allCharts =
            BookingEngine.createAllShowtimeCharts
                BookingEngine.availableShowtimes
                BookingEngine.totalRows
                BookingEngine.totalCols
            |> BookingEngine.applySavedTickets savedTickets

        let lblTitle =
            new Label(
                Text = "Cinema Seat Reservation System",
                Location = Point(20, 15),
                Font = fontTitle,
                AutoSize = true
            )

        let lblStats =
            new Label(
                Location = Point(20, 48),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                ForeColor = Color.DimGray,
                AutoSize = true
            )

        let grpSeats =
            new GroupBox(
                Text = "Cinema Hall Seat Layout (5 Rows x 8 Columns)",
                Location = Point(20, 80),
                Size = Size(560, 460),
                Font = fontBold
            )

        let lblScreen =
            new Label(
                Text = "[   CINEMA SCREEN THIS WAY   ]",
                Location = Point(60, 28),
                Size = Size(440, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.DarkSlateGray,
                ForeColor = Color.White,
                Font = fontBold
            )

        grpSeats.Controls.Add(lblScreen)

        let lblLegendFree =
            new Label(
                Text = "Green = Available",
                Location = Point(30, 415),
                Size = Size(140, 24),
                BackColor = Color.LightGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            )

        let lblLegendBooked =
            new Label(
                Text = "Red = Reserved",
                Location = Point(185, 415),
                Size = Size(140, 24),
                BackColor = Color.LightCoral,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            )

        grpSeats.Controls.Add(lblLegendFree)
        grpSeats.Controls.Add(lblLegendBooked)

        let grpBooking =
            new GroupBox(Text = "Book a Ticket", Location = Point(600, 80), Size = Size(310, 460), Font = fontBold)

        let lblName =
            new Label(
                Text = "Customer Name:",
                Location = Point(20, 32),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.0f)
            )

        let txtName =
            new TextBox(Location = Point(20, 54), Size = Size(265, 27), Font = fontRegular)

        let lblShowtime =
            new Label(
                Text = "Select Showtime:",
                Location = Point(20, 92),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.0f)
            )

        let cmbShowtime =
            new ComboBox(
                Location = Point(20, 114),
                Size = Size(265, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = fontRegular
            )

        BookingEngine.availableShowtimes
        |> List.iter (fun s -> cmbShowtime.Items.Add(s) |> ignore)

        cmbShowtime.SelectedIndex <- 0

        let getSelectedShowtime () = string cmbShowtime.SelectedItem

        let lblRow =
            new Label(
                Text = "Row Index (1-5):",
                Location = Point(20, 155),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.0f)
            )

        let numRow =
            new NumericUpDown(
                Location = Point(20, 177),
                Size = Size(120, 27),
                Minimum = 1M,
                Maximum = decimal BookingEngine.totalRows,
                Value = 1M,
                Font = fontRegular
            )

        let lblCol =
            new Label(
                Text = "Col Index (1-8):",
                Location = Point(165, 155),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.0f)
            )

        let numCol =
            new NumericUpDown(
                Location = Point(165, 177),
                Size = Size(120, 27),
                Minimum = 1M,
                Maximum = decimal BookingEngine.totalCols,
                Value = 1M,
                Font = fontRegular
            )

        let btnBook =
            new Button(
                Text = "Confirm && Book Seat",
                Location = Point(20, 222),
                Size = Size(265, 42),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.0f, FontStyle.Bold)
            )

        let btnViewTickets =
            new Button(
                Text = "View Saved Tickets (tickets.txt)",
                Location = Point(20, 276),
                Size = Size(265, 36),
                BackColor = Color.Gainsboro,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.0f, FontStyle.Bold)
            )

        let lblLastTicket =
            new Label(
                Text = "Last Booked Ticket:\nNo bookings made in this session yet.",
                Location = Point(20, 326),
                Size = Size(265, 115),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke,
                Padding = Padding(8),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular)
            )

        grpBooking.Controls.Add(lblName)
        grpBooking.Controls.Add(txtName)
        grpBooking.Controls.Add(lblShowtime)
        grpBooking.Controls.Add(cmbShowtime)
        grpBooking.Controls.Add(lblRow)
        grpBooking.Controls.Add(numRow)
        grpBooking.Controls.Add(lblCol)
        grpBooking.Controls.Add(numCol)
        grpBooking.Controls.Add(btnBook)
        grpBooking.Controls.Add(btnViewTickets)
        grpBooking.Controls.Add(lblLastTicket)

        let seatButtons =
            Array2D.init BookingEngine.totalRows BookingEngine.totalCols (fun rIdx cIdx ->
                let r = rIdx + 1
                let c = cIdx + 1

                let btn =
                    new Button(
                        Location = Point(28 + cIdx * 63, 72 + rIdx * 64),
                        Size = Size(58, 54),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8.0f, FontStyle.Bold)
                    )

                btn.Click.Add (fun _ ->
                    numRow.Value <- decimal r
                    numCol.Value <- decimal c

                    let currentShowChart =
                        BookingEngine.getChartForShowtime (getSelectedShowtime ()) allCharts

                    let seatOpt =
                        currentShowChart
                        |> List.tryFind (fun ((sr, sc), _) -> sr = r && sc = c)

                    match seatOpt with
                    | Some (_, Reserved ticket) ->
                        MessageBox.Show(
                            sprintf
                                "Seat (Row %d, Col %d) is already reserved for this showtime.\n\nTicket ID: %s\nCustomer: %s\nShowtime: %s"
                                r
                                c
                                ticket.TicketId
                                ticket.CustomerName
                                ticket.Showtime,
                            "Seat Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        )
                        |> ignore
                    | _ -> ())

                grpSeats.Controls.Add(btn)
                btn)

        let refreshUI () =
            let selectedShow = getSelectedShowtime ()
            let currentShowChart = BookingEngine.getChartForShowtime selectedShow allCharts

            grpSeats.Text <- sprintf "Seat Layout — %s" selectedShow

            currentShowChart
            |> List.iter (fun ((r, c), status) ->
                let btn = seatButtons.[r - 1, c - 1]

                match status with
                | Available ->
                    btn.BackColor <- Color.LightGreen
                    btn.Text <- sprintf "R%d-C%d\nFree" r c
                | Reserved _ ->
                    btn.BackColor <- Color.LightCoral
                    btn.Text <- sprintf "R%d-C%d\nBooked" r c)

            let freeCount = BookingEngine.countAvailable currentShowChart
            let bookedCount = BookingEngine.countReserved currentShowChart

            lblStats.Text <-
                sprintf "[%s]   Available Seats: %d   |   Reserved Seats: %d" selectedShow freeCount bookedCount

        cmbShowtime.SelectedIndexChanged.Add(fun _ -> refreshUI ())

        btnBook.Click.Add (fun _ ->
            let row = int numRow.Value
            let col = int numCol.Value
            let customer = txtName.Text
            let showtime = getSelectedShowtime ()

            let outcome =
                BookingEngine.bookSeat BookingEngine.validateBookingInput customer showtime row col allCharts

            match outcome with
            | InvalidInput reason ->
                MessageBox.Show(reason, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                |> ignore

            | SeatAlreadyTaken existing ->
                MessageBox.Show(
                    sprintf
                        "Double-booking prevented!\nSeat (Row %d, Col %d) is already booked for %s.\n\nTicket ID: %s\nCustomer: %s"
                        existing.Row
                        existing.Column
                        existing.Showtime
                        existing.TicketId
                        existing.CustomerName,
                    "Seat Already Reserved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
                |> ignore

            | BookingSuccess (newCharts, ticket) ->
                match Storage.saveTicketToFile ticket with
                | Error fileErr ->
                    MessageBox.Show(fileErr, "File Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    |> ignore
                | Ok () ->
                    allCharts <- newCharts
                    refreshUI ()
                    txtName.Clear()

                    lblLastTicket.Text <-
                        sprintf
                            "Last Booked Ticket:\nID: %s\nName: %s\nSeat: Row %d, Col %d\nShow: %s"
                            ticket.TicketId
                            ticket.CustomerName
                            ticket.Row
                            ticket.Column
                            ticket.Showtime

                    MessageBox.Show(
                        sprintf
                            "Booking Confirmed!\n\nTicket ID: %s\nSeat: Row %d, Column %d\nShowtime: %s\nSaved to %s"
                            ticket.TicketId
                            ticket.Row
                            ticket.Column
                            ticket.Showtime
                            Storage.filePath,
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )
                    |> ignore)

        btnViewTickets.Click.Add (fun _ ->
            let summary = Storage.readAllTicketsSummary ()
            showTicketsDialog summary)

        form.Controls.Add(lblTitle)
        form.Controls.Add(lblStats)
        form.Controls.Add(grpSeats)
        form.Controls.Add(grpBooking)

        refreshUI ()
        form

    [<STAThread>]
    [<EntryPoint>]
    let main _ =
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)
        Application.Run(createMainForm ())
        0
