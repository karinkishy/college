import java.util.Scanner;

public class HotelManagementSystem {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);

        String hotelName = "Grand Horizon Hotel";
        String hotelAddress = "ул. Тверская, д. 15, г. Москва";
        String hotelPhone = "+7 (495) 123-45-67";
        int totalRooms = 120;
        int availableRooms = 34;
        float hotelRating = 4.8f;
        char hotelCategory = 'A';
        boolean isOpen = true;

        System.out.println("=== ИНФОРМАЦИЯ О ГОСТИНИЦЕ ===");
        System.out.println("Название: " + hotelName);
        System.out.println("Адрес: " + hotelAddress);
        System.out.println("Телефон: " + hotelPhone);
        System.out.println("Всего номеров: " + totalRooms);
        System.out.println("Свободных номеров: " + availableRooms);
        System.out.println("Рейтинг: " + hotelRating);
        System.out.println("Категория: " + hotelCategory);
        System.out.println("Открыта: " + (isOpen ? "Да" : "Нет"));
        System.out.println();

        String clientName = "Иванов Иван Иванович";
        int clientAge = 28;
        String clientPassport = "4510 654321";
        String clientPhone = "+7 (999) 765-43-21";
        double clientBalance = 50000.0;
        boolean isRegistered = true;

        System.out.println("=== АНКЕТА КЛИЕНТА ===");
        System.out.println("ФИО / Имя: " + clientName);
        System.out.println("Возраст: " + clientAge);
        System.out.println("Документ: " + clientPassport);
        System.out.println("Телефон: " + clientPhone);
        System.out.printf("Баланс: %.2f%n", clientBalance);
        System.out.println("Зарегистрирован: " + (isRegistered ? "Да" : "Нет"));
        System.out.println();

        int roomNumber = 305;
        String roomType = "Deluxe";
        double roomPrice = 6500.0;
        int roomFloor = 3;
        boolean hasWiFi = true;
        int bedCount = 2;
        char roomStatus = 'F';

        System.out.println("=== ИНФОРМАЦИЯ О НОМЕРЕ ===");
        System.out.println("Номер комнаты: " + roomNumber);
        System.out.println("Тип номера: " + roomType);
        System.out.printf("Стоимость за сутки: %.2f%n", roomPrice);
        System.out.println("Этаж: " + roomFloor);
        System.out.println("Наличие Wi-Fi: " + (hasWiFi ? "Есть" : "Нет"));
        System.out.println("Количество кроватей: " + bedCount);
        System.out.println("Состояние номера: " + (roomStatus == 'F' ? "Свободен (F)" : "Занят (B)"));
        System.out.println();

        long bookingId = 2026112701L;

        System.out.print("Введите количество дней проживания (или 0 для значения по умолчанию 4): ");
        int inputDays = scanner.nextInt();
        int daysOfStay = (inputDays > 0) ? inputDays : 4;

        double totalStayCost = roomPrice * daysOfStay;

        System.out.print("Введите размер скидки в % (например, 10): ");
        double discount = scanner.nextDouble();

        double finalCost = totalStayCost * (1.0 - discount / 100.0);

        System.out.print("Введите сумму внесённой оплаты: ");
        double paymentAmount = scanner.nextDouble();

        double remainingDebt = finalCost - paymentAmount;
        if (remainingDebt < 0) {
            remainingDebt = 0.0;
        }

        roomStatus = 'B';
        if (availableRooms > 0) {
            availableRooms--;
        }

        String bookingStatus = (remainingDebt == 0.0) ? "Оплачено полностью" : "Частично оплачено / Ожидает доплаты";

        System.out.println();
        System.out.println("==========================================");
        System.out.println("        ИТОГОВЫЙ ОТЧЁТ О БРОНИРОВАНИИ");
        System.out.println("==========================================");
        System.out.println("ID бронирования:        " + bookingId);
        System.out.println("Название гостиницы:     " + hotelName);
        System.out.println("ФИО клиента:            " + clientName);
        System.out.println("Номер комнаты:          " + roomNumber);
        System.out.println("Тип номера:             " + roomType);
        System.out.println("Дней проживания:        " + daysOfStay);
        System.out.printf("Стоимость проживания:   %.2f%n", totalStayCost);
        System.out.printf("Размер скидки:          %.1f%%%n", discount);
        System.out.printf("Итоговая сумма:         %.2f%n", finalCost);
        System.out.printf("Внесённая оплата:       %.2f%n", paymentAmount);
        System.out.printf("Остаток задолженности:  %.2f%n", remainingDebt);
        System.out.println("Статус бронирования:    " + bookingStatus);
        System.out.println("==========================================");

        scanner.close();
    }
}