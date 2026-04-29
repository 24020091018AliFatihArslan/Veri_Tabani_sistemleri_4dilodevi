package sepetuygulamasi;

import java.sql.*;
import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.awt.*;

public class SepetYonetimi extends javax.swing.JFrame {

    private String connStr = "jdbc:sqlserver://localhost\\FATIH;databaseName=SepetDB;user=sa;password=;encrypt=false;trustServerCertificate=true;";
    private int selectedSepetId = -1;

    public SepetYonetimi() {
        initComponents();
        styleUI();
        loadSepetler();

        tblSepet.getSelectionModel().addListSelectionListener(e -> {
            if (!e.getValueIsAdjusting() && tblSepet.getSelectedRow() != -1) {
                selectedSepetId = (int) tblSepet.getValueAt(tblSepet.getSelectedRow(), 0);
                String musteri = (String) tblSepet.getValueAt(tblSepet.getSelectedRow(), 1);
                lblStatus.setText("İstiklal Seçili: " + musteri);
                loadUrunler(selectedSepetId);
            }
        });

        btnSepetEkle.addActionListener(evt -> addSepet());
        btnSepetSil.addActionListener(evt -> deleteSepet());
        btnUrunEkle.addActionListener(evt -> addUrun());
        btnUrunSil.addActionListener(evt -> deleteUrun());
    }

    private void deleteSepet() {
        if (tblSepet.getSelectedRow() == -1) return;
        int id = (int) tblSepet.getValueAt(tblSepet.getSelectedRow(), 0);
        try (Connection conn = DriverManager.getConnection(connStr)) {
            PreparedStatement pstmt = conn.prepareStatement("DELETE FROM sepet WHERE id = ?");
            pstmt.setInt(1, id);
            pstmt.executeUpdate();
            loadSepetler();
            ((DefaultTableModel)tblUrunler.getModel()).setRowCount(0);
        } catch (SQLException e) { e.printStackTrace(); }
    }

    private void deleteUrun() {
        if (tblUrunler.getSelectedRow() == -1) return;
        int id = (int) tblUrunler.getValueAt(tblUrunler.getSelectedRow(), 0);
        try (Connection conn = DriverManager.getConnection(connStr)) {
            PreparedStatement pstmt = conn.prepareStatement("DELETE FROM sepet_urun WHERE id = ?");
            pstmt.setInt(1, id);
            pstmt.executeUpdate();
            loadUrunler(selectedSepetId);
        } catch (SQLException e) { e.printStackTrace(); }
    }

    private void styleUI() {
        try { UIManager.setLookAndFeel(UIManager.getSystemLookAndFeelClassName()); } catch (Exception e) {}
        java.awt.Color darkBg = Color.BLACK;
        java.awt.Color panelBg = new java.awt.Color(25, 25, 25);
        getContentPane().setBackground(darkBg);
        setTitle("🏙️ İstiklal Yönetim Sistemi | Java");
        setupTable(tblSepet, panelBg, Color.WHITE);
        setupTable(tblUrunler, panelBg, Color.WHITE);
        lblStatus.setForeground(new java.awt.Color(148, 163, 184));
        lblStatus.setFont(new java.awt.Font("Segoe UI", java.awt.Font.BOLD, 13));
    }

    private void setupTable(JTable table, Color bg, Color fg) {
        table.setBackground(bg);
        table.setForeground(fg);
        table.setRowHeight(25);
        table.getTableHeader().setBackground(bg.darker());
        table.getTableHeader().setForeground(fg);
    }

    private void loadSepetler() {
        DefaultTableModel model = (DefaultTableModel) tblSepet.getModel();
        model.setRowCount(0);
        try (Connection conn = DriverManager.getConnection(connStr)) {
            ResultSet rs = conn.createStatement().executeQuery("SELECT * FROM sepet");
            while (rs.next()) { model.addRow(new Object[]{rs.getInt("id"), rs.getString("musteri_adi"), rs.getString("durum")}); }
        } catch (SQLException e) { e.printStackTrace(); }
    }

    private void loadUrunler(int sepetId) {
        DefaultTableModel model = (DefaultTableModel) tblUrunler.getModel();
        model.setRowCount(0);
        try (Connection conn = DriverManager.getConnection(connStr)) {
            PreparedStatement pstmt = conn.prepareStatement("SELECT * FROM sepet_urun WHERE sepet_id = ?");
            pstmt.setInt(1, sepetId);
            ResultSet rs = pstmt.executeQuery();
            while (rs.next()) { model.addRow(new Object[]{rs.getInt("id"), rs.getString("urun_adi"), rs.getDouble("fiyat")}); }
        } catch (SQLException e) { e.printStackTrace(); }
    }

    private void addSepet() {
        try (Connection conn = DriverManager.getConnection(connStr)) {
            PreparedStatement pstmt = conn.prepareStatement("INSERT INTO sepet (musteri_adi, durum) VALUES (?, ?)");
            pstmt.setString(1, txtMusteriAdi.getText());
            pstmt.setString(2, "aktif");
            pstmt.executeUpdate();
            loadSepetler();
        } catch (SQLException e) { e.printStackTrace(); }
    }

    private void addUrun() {
        if (selectedSepetId == -1) return;
        try (Connection conn = DriverManager.getConnection(connStr)) {
            PreparedStatement pstmt = conn.prepareStatement("INSERT INTO sepet_urun (sepet_id, urun_adi, adet, fiyat) VALUES (?, ?, 1, ?)");
            pstmt.setInt(1, selectedSepetId);
            pstmt.setString(2, txtUrunAdi.getText());
            pstmt.setDouble(3, Double.parseDouble(txtFiyat.getText()));
            pstmt.executeUpdate();
            loadUrunler(selectedSepetId);
        } catch (Exception e) { e.printStackTrace(); }
    }

    private void initComponents() {
        txtMusteriAdi = new JTextField();
        btnSepetEkle = new JButton("Sepet Ekle");
        btnSepetSil = new JButton("Sil");
        scrollSepet = new JScrollPane();
        tblSepet = new JTable();
        txtUrunAdi = new JTextField();
        txtFiyat = new JTextField();
        btnUrunEkle = new JButton("Ürün Ekle");
        btnUrunSil = new JButton("Sil");
        scrollUrunler = new JScrollPane();
        tblUrunler = new JTable();
        lblStatus = new JLabel("İstiklal: Lütfen sepet seçin");

        setDefaultCloseOperation(WindowConstants.EXIT_ON_CLOSE);
        setLayout(null);

        txtMusteriAdi.setBounds(20, 20, 150, 30);
        add(txtMusteriAdi);
        btnSepetEkle.setBounds(180, 20, 120, 30);
        add(btnSepetEkle);
        btnSepetSil.setBounds(310, 20, 60, 30);
        add(btnSepetSil);

        tblSepet.setModel(new DefaultTableModel(new Object[][]{}, new String[]{"ID", "Müşteri", "Durum"}));
        scrollSepet.setViewportView(tblSepet);
        scrollSepet.setBounds(20, 60, 540, 150);
        add(scrollSepet);

        lblStatus.setBounds(20, 215, 400, 20);
        add(lblStatus);

        txtUrunAdi.setBounds(20, 240, 150, 30);
        add(txtUrunAdi);
        txtFiyat.setBounds(180, 240, 80, 30);
        add(txtFiyat);
        btnUrunEkle.setBounds(270, 240, 100, 30);
        add(btnUrunEkle);
        btnUrunSil.setBounds(380, 240, 70, 30);
        add(btnUrunSil);

        tblUrunler.setModel(new DefaultTableModel(new Object[][]{}, new String[]{"ID", "Ürün", "Fiyat"}));
        scrollUrunler.setViewportView(tblUrunler);
        scrollUrunler.setBounds(20, 280, 540, 150);
        add(scrollUrunler);

        setSize(600, 500);
        setLocationRelativeTo(null);
    }

    public static void main(String args[]) {
        java.awt.EventQueue.invokeLater(() -> new SepetYonetimi().setVisible(true));
    }

    private JButton btnSepetEkle, btnSepetSil, btnUrunEkle, btnUrunSil;
    private JTable tblSepet, tblUrunler;
    private JTextField txtFiyat, txtMusteriAdi, txtUrunAdi;
    private JLabel lblStatus;
    private JScrollPane scrollSepet, scrollUrunler;
}
