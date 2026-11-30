export default function Hero() {
  return (
    <section
      className="relative isolate min-h-[480px] md:min-h-[630px] w-full overflow-hidden bg-cover bg-center"
      style={{ backgroundImage: "url('/images/hero.jpg')" }}
    >
      <div className="absolute inset-0 bg-gradient-to-l from-[#261916]/90 via-[#261916]/60 to-transparent" />

      <div className="relative z-10 mx-auto flex min-h-[480px] md:min-h-[630px] max-w-7xl items-center justify-start px-5 sm:px-8 lg:px-6 py-14 md:py-20">
        <div className="max-w-xl space-y-4 md:space-y-6 text-right">
          <span className="text-xs md:text-sm font-medium tracking-widest text-[#B69A68]">
            SWEETNESS IN EVERY MOMENT
          </span>

          <h1 className="text-3xl sm:text-4xl md:text-5xl font-bold leading-relaxed md:leading-tight text-[#F5EFE5]">
            تجربه‌ای شیرین
            <br />
            از طعم‌های خاص
          </h1>

          <p className="text-sm sm:text-base md:text-lg leading-8 md:leading-9 text-[#F5EFE5]/80">
            با مجموعه‌ای از شیرینی‌ها و دسرهای دست‌ساز، لحظات خود را به تجربه‌ای
            فراموش‌نشدنی تبدیل کنید.
          </p>

          <button className="rounded-full bg-[#B69A68] px-6 md:px-8 py-3 text-sm md:text-base font-medium text-[#261916] transition hover:bg-[#F5EFE5]">
            مشاهده محصولات
          </button>
        </div>
      </div>
    </section>
  );
}
